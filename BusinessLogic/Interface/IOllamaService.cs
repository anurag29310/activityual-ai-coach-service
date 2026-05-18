namespace AICoachService.BusinessLogic.Interface
{
    public interface IOllamaService
    {
        Task<string> GenerateResponseAsync(string prompt);
    }
}
