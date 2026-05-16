using AICoachService.DTOs;
using System.Net.Http;

namespace AICoachService.BusinessLogic.Implementation
{
    public class EmbeddingService
    {
        private readonly ChromaDbService _chromaDbService;
        private readonly HttpClient _httpClient;

        public EmbeddingService(
            ChromaDbService chromaDbService, HttpClient httpClient)
        {
            _chromaDbService = chromaDbService;
            _httpClient = httpClient;
        }

        public async Task StoreActivityLogAsync(Guid userId, Guid activityId,
            string content)
        {
            var document = new ActivityEmbeddingDocument
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                ActivityId = activityId,
                Content = content,
                CreatedAt = DateTime.UtcNow
            };

            await _chromaDbService.AddDocumentAsync(document);
        }

        public async Task<List<float>> GenerateEmbeddingAsync(string text)
        {
            var request = new
            {
                model = "mistral",
                prompt = text
            };

            var response = await _httpClient.PostAsJsonAsync("/api/embeddings", request);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content.ReadFromJsonAsync<
                    EmbeddingResponse>();

            return result!.Embedding;
        }
    }
}
