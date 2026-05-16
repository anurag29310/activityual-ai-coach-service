using AICoachService.DTOs;
using System.Text;
using System.Text.Json;

namespace AICoachService.BusinessLogic.Implementation
{
    public class ChromaDbService
    {
        private readonly HttpClient _httpClient;

        public ChromaDbService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task AddDocumentAsync(
            ActivityEmbeddingDocument document)
        {
            var payload = new
            {
                ids = new[] { document.Id },
                documents = new[] { document.Content }
            };

            var json = JsonSerializer.Serialize(payload);

            await _httpClient.PostAsync(
                "/api/v1/collections/activity-logs/add",
                new StringContent(json,
                    Encoding.UTF8,
                    "application/json"));
        }
    }
}
