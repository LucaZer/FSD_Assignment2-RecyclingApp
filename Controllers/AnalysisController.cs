using System.Security.Claims;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FSD_Assignment2.Repositories;
using FSD_Assignment2.ViewModels;
using FSD_Assignment2.Domain;
using FSD_Assignment2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SkiaSharp;

namespace FSD_Assignment2.Controllers;

[Authorize]
public class AnalysisController(IRecyclingRepository scans, CodexAnalysis codex, IConfiguration config) : ControllerBase
{
    [HttpPost("/api/analyse")]
    [EnableRateLimiting("analysis")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Analyse([FromForm] UploadViewModel model, CancellationToken token)
    {
        var image = model.Image;
        if (image is null || image.Length == 0) return BadRequest(new { message = "Select an image." });
        if (!ModelState.IsValid) return BadRequest(new { message = "Invalid upload. Choose a JPEG or PNG up to 5 MB." });
        if (image.Length > 5 * 1024 * 1024) return BadRequest(new { message = "Maximum file size is 5 MB." });

        using var stream = image.OpenReadStream();
        string extension;
        try
        {
            using var codec = SKCodec.Create(new SKManagedStream(stream, false)) ?? throw new InvalidDataException();
            var info = codec.Info;
            if ((long)info.Width * info.Height > 20000000)
                return BadRequest(new { message = "Choose an image under 20 megapixels." });
            extension = codec.EncodedFormat switch
            {
                SKEncodedImageFormat.Jpeg when image.ContentType == "image/jpeg" => ".jpg",
                SKEncodedImageFormat.Png when image.ContentType == "image/png" => ".png",
                _ => throw new InvalidDataException()
            };
            using var pixels = new SKBitmap(info.Width, info.Height);
            if (codec.GetPixels(pixels.Info, pixels.GetPixels()) != SKCodecResult.Success)
                throw new InvalidDataException();
        }
        catch (Exception)
        {
            return BadRequest(new { message = "Upload a valid JPEG or PNG image." });
        }

        var directory = Directory.CreateTempSubdirectory("scan-");
        Feedback feedback;
        try
        {
            var path = Path.Combine(directory.FullName, "photo" + extension);
            stream.Position = 0;
            await using (var file = System.IO.File.Create(path))
                await stream.CopyToAsync(file, token);
            feedback = await codex.AnalyseAsync(path, token);
        }
        catch (Exception)
        {
            return StatusCode(503, new { message = "Codex CLI unavailable or returned invalid feedback." });
        }
        finally
        {
            directory.Delete(true);
        }

        var record = new RecyclingApp
        {
            Id = Guid.NewGuid(), UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            CreatedAt = DateTime.UtcNow, DetectedObject = feedback.DetectedObject,
            RecyclingStatus = feedback.RecyclingStatus, CloudinaryPublicId = $"scans/{Guid.NewGuid():N}"
        };
        Cloudinary cloud;
        try
        {
            cloud = new Cloudinary(new Account(config["Cloudinary:CloudName"], config["Cloudinary:ApiKey"], config["Cloudinary:ApiSecret"]));
            stream.Position = 0;
            var upload = await cloud.UploadAsync(new ImageUploadParams
            {
                File = new FileDescription("photo" + extension, stream),
                PublicId = record.CloudinaryPublicId, Overwrite = false
            }, token);
            if (upload.Error != null || upload.PublicId != record.CloudinaryPublicId) throw new InvalidDataException();
        }
        catch (Exception)
        {
            return StatusCode(503, new { message = "Cloudinary upload unavailable." });
        }
        try
        {
            await scans.AddScanAsync(record);
        }
        catch
        {
            await cloud.DestroyAsync(new DeletionParams(record.CloudinaryPublicId));
            throw;
        }
        Response.Headers.Location = "/results/" + record.Id;
        return Ok(feedback);
    }
}
