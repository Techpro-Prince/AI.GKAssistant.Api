using AI.GKAssistant.Api.Interfaces;
using AI.GKAssistant.Api.Models;
using AI.GKAssistant.Api.Prompts;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AI.GKAssistant.Api.Services
{
    public class ApiAIService : IApiAIService
    {
        private readonly HttpClient _httpClient;
        private readonly GeminiOptions _geminiOptions;

        public ApiAIService(IHttpClientFactory httpClientFactory, IOptions<GeminiOptions> options)
        {
            _httpClient = httpClientFactory.CreateClient();
            _geminiOptions = options.Value;
        }

        public async Task<string> AskGeminiQuestionAsync(string question, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_geminiOptions.Model))
                throw new InvalidOperationException("Gemini model is not configured.");

            if (string.IsNullOrWhiteSpace(_geminiOptions.ApiKey))
                throw new InvalidOperationException("Gemini API key is not configured.");

            var requestPayload = new GeminiRequest
            {
                Model = _geminiOptions.Model,
                Stream = false,
                Messages =
                [
                    new GeminiMessage
                    {
                        Role = "user",
                        Content = GKPromptBuilder.BuildPrompt(question)
                    }
                ]
            };

            var url = $"{_geminiOptions.BaseUrl?.TrimEnd('/')}{_geminiOptions.ChatEndpoint}";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _geminiOptions.ApiKey);
            httpRequest.Content = JsonContent.Create(requestPayload);

            using var response = await _httpClient.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            var geminiResponse = await response.Content.ReadFromJsonAsync<GeminiResponse>();

            return geminiResponse?.Response ?? "No response";
        }
    }
}