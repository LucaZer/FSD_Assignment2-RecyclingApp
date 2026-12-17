namespace FSD_Assignment2.ViewModels;

public class ScanResultViewModel
{
    public Guid Id { get; init; }
    public required string DetectedObject { get; init; }
    public required string RecyclingStatus { get; init; }
    public required string CloudinaryPublicId { get; init; }
    public DateTime CreatedAt { get; init; }
}
