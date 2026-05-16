using AICoachService.BusinessLogic.Interface;
using AICoachService.DTOs;

namespace AICoachService.BusinessLogic.Implementation
{
    public class CoachService
    {
        private readonly IVectorStoreService _vectorStoreService;
        private readonly IOllamaService _ollamaService;

        public CoachService(
            IVectorStoreService vectorStoreService,
            IOllamaService ollamaService)
        {
            _vectorStoreService = vectorStoreService;
            _ollamaService = ollamaService;
        }

        public async Task<CoachResponse> AskQuestionAsync(
            CoachQuestionRequest request)
        {
            // Retrieve relevant logs automatically
            var logs =
                await _vectorStoreService.SearchRelevantLogsAsync(
                    request.UserId,
                    request.Question);

            var prompt =
                BuildPrompt(request.Question, logs);

            var answer =
                await _ollamaService
                    .GenerateResponseAsync(prompt);

            return new CoachResponse
            {
                Answer = answer,
                ContextLogs = logs
            };
        }

        private string BuildPrompt(
            string question,
            List<string> logs)
        {
            return $"""
                        Answer ONLY using the logs below.
                        Logs:
                        {string.Join("\n", logs)}
                        Question:
                        {question}
                        """;
        }
    }
}
