using FSD_Assignment2.Domain;
using FSD_Assignment2.ViewModels;

namespace FSD_Assignment2.Repositories;

public interface IRecyclingRepository
{
    Task<ScanHistoryPage> GetUserScansAsync(string userId, int page, CancellationToken token);
    Task<ScanResultViewModel?> GetScanByIdAsync(Guid id, string userId, CancellationToken token);
    Task AddScanAsync(RecyclingApp scan);
}
