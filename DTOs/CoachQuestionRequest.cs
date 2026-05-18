namespace AICoachService.DTOs
{
    public class CoachQuestionRequest
    {
        public Guid UserId { get; set; }

        public string Question { get; set; } = default!;
    }
}
