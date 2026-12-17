using FSD_Assignment2.Data;
using FSD_Assignment2.Domain;
using FSD_Assignment2.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FSD_Assignment2.Repositories;

public class RecyclingRepository(AppDBContext database) : IRecyclingRepository
{
    private IQueryable<ScanResultViewModel> ScansFor(string userId) =>
        database.RecyclingApp.AsNoTracking()
            .Where(scan => scan.UserId == userId)
            .Select(scan => new ScanResultViewModel
            {
                Id = scan.Id,
                DetectedObject = scan.DetectedObject,
                RecyclingStatus = scan.RecyclingStatus,
                CloudinaryPublicId = scan.CloudinaryPublicId,
                CreatedAt = scan.CreatedAt
            });

    public async Task<ScanHistoryPage> GetUserScansAsync(string userId, int page, CancellationToken token)
    {
        const int pageSize = 12;
        var scans = ScansFor(userId);
        var counts = await scans.GroupBy(scan => scan.RecyclingStatus)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.Status, row => row.Count, token);

        var total = counts.Values.Sum();
        var pageCount = Math.Max(1, (int)Math.Ceiling((double)total / pageSize));
        page = Math.Clamp(page, 1, pageCount);
        var items = await scans.OrderByDescending(scan => scan.CreatedAt)
            .ThenByDescending(scan => scan.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(token);

        return new ScanHistoryPage(items, page, pageCount, total,
            counts.GetValueOrDefault("recyclable"),
            counts.GetValueOrDefault("unsure"),
            counts.GetValueOrDefault("not_recyclable"));
    }

    public Task<ScanResultViewModel?> GetScanByIdAsync(Guid id, string userId, CancellationToken token) =>
        ScansFor(userId).SingleOrDefaultAsync(scan => scan.Id == id, token);

    public async Task AddScanAsync(RecyclingApp scan)
    {
        database.RecyclingApp.Add(scan);
        await database.SaveChangesAsync();
    }
}
