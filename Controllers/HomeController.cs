using System.Security.Claims;
using FSD_Assignment2.Repositories;
using FSD_Assignment2.ViewModels;
using FSD_Assignment2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FSD_Assignment2.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class HomeController(IRecyclingRepository scans) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public IActionResult Index() => View(new UploadViewModel());

    [HttpGet("/history")]
    public async Task<IActionResult> History(CancellationToken token, int page = 1) =>
        View(await scans.GetUserScansAsync(UserId, page, token));

    [HttpGet("/results/{id:guid}")]
    public async Task<IActionResult> Result(Guid id, CancellationToken token, int page = 1)
    {
        ViewData["HistoryPage"] = Math.Max(1, page);
        var scan = await scans.GetScanByIdAsync(id, UserId, token);
        return scan == null ? NotFound() : View(scan);
    }

    [AllowAnonymous]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
}
