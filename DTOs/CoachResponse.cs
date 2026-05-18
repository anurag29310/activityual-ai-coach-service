namespace AICoachService.DTOs
{
    public class CoachResponse
    {
        public string Answer { get; set; } = default!;

        public List<string> ContextLogs { get; set; }
            = new();
    }
}
