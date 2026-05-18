namespace AICoachService.DTOs
{
    public class ActivityEmbeddingDocument
    {
        public string Id { get; set; } = default!;

        public Guid UserId { get; set; }

        public Guid ActivityId { get; set; }

        public string Content { get; set; } = default!;

        public DateTime CreatedAt { get; set; }
    }
}
