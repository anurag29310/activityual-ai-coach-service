using AICoachService.BusinessLogic.Interface;
using System.Text.Json;

namespace AICoachService.BusinessLogic.Implementation
{
    public class VectorStoreService : IVectorStoreService
    {
        private readonly HttpClient _httpClient;
        private readonly EmbeddingService _embeddingService;

        public VectorStoreService(HttpClient httpClient, EmbeddingService embeddingService)
        {
            _httpClient = httpClient;
            _embeddingService = embeddingService;
        }

        public async Task StoreActivityLogAsync(
            Guid userId,
            Guid activityId,
            string content)
        {
            // Generate embedding
            var embedding =
                await _embeddingService
                    .GenerateEmbeddingAsync(content);

            var payload = new
            {
                ids = new[]
                {
                Guid.NewGuid().ToString()
            },
                documents = new[]
                {
                content
            },
                embeddings = new[]
                {
                embedding
            },
                metadatas = new[]
                {
                new
                {
                    userId,
                    activityId
                }
            }
            };

            await _httpClient.PostAsJsonAsync(
                "/api/v1/collections/activity-logs/add",
                payload);
        }

        public async Task<List<string>> SearchRelevantLogsAsync(
            Guid userId,
            string question)
        {
            // Convert question to embedding
            var questionEmbedding =
                await _embeddingService
                    .GenerateEmbeddingAsync(question);

            var payload = new
            {
                query_embeddings = new[]
                {
                questionEmbedding
            },

                n_results = 5
            };

            var response =
                await _httpClient.PostAsJsonAsync(
                    "/api/v1/collections/activity-logs/query",
                    payload);

            var json =
                await response.Content.ReadAsStringAsync();

            using var document =
                JsonDocument.Parse(json);

            var logs = new List<string>();

            var documents =
                document.RootElement
                    .GetProperty("documents")[0];

            foreach (var item in documents.EnumerateArray())
            {
                logs.Add(item.GetString()!);
            }

            return logs;
        }
    }
}
