namespace FSD_Assignment2.ViewModels;

public record ScanHistoryPage(
    IReadOnlyList<ScanResultViewModel> Items,
    int PageNumber,
    int PageCount,
    int Total,
    int Recyclable,
    int Unsure,
    int NotRecyclable);
