using AICoachService.BusinessLogic.Interface;
using Microsoft.SemanticKernel;

namespace AICoachService.BusinessLogic.Implementation
{
    public class OllamaService : IOllamaService
    {
        private readonly Kernel _kernel;

        public OllamaService(Kernel kernel)
        {
            _kernel = kernel;
        }

        public async Task<string> GenerateResponseAsync(string prompt)
        {
            var response = await _kernel.InvokePromptAsync(prompt);

            return response.ToString();
        }
    }
}