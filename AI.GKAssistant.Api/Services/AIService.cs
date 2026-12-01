using AI.GKAssistant.Api.Interfaces;
using AI.GKAssistant.Api.Models;
using AI.GKAssistant.Api.Prompts;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace AI.GKAssistant.Api.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly OllamaOptions _ollamaOptions;
        public AIService(IHttpClientFactory httpClientFactory, IOptions<OllamaOptions> options)
        {
            _httpClient = httpClientFactory.CreateClient();
            _ollamaOptions = options.Value;
        }

        public async Task<string> AskQuestionAsync(string question)
        {
            if (string.IsNullOrWhiteSpace(_ollamaOptions.Model))
                throw new InvalidOperationException("Ollama model is not configured.");

            var request = new OllamaRequest
            {
                Model = _ollamaOptions?.Model!,
                Prompt = GKPromptBuilder.BuildPrompt(question),
                Stream = false
            };

            var response = await _httpClient.PostAsJsonAsync($"{_ollamaOptions?.BaseUrl}{_ollamaOptions?.GenerateEndpoint}", request);
            response.EnsureSuccessStatusCode();
            var ollamaResponse = await response.Content.ReadFromJsonAsync<OllamaResponse>();
            return ollamaResponse?.Response ?? "No response";
        }
    }
}
