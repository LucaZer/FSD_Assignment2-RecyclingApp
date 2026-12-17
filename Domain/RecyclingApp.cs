namespace FSD_Assignment2.Domain
{
    public class RecyclingApp
    {
        public Guid Id { get; set; }
        public required string UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public required string CloudinaryPublicId { get; set; }
        public required string DetectedObject { get; set; }
        public required string RecyclingStatus { get; set; }
    }
}
