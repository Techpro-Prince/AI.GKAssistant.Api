namespace AI.GKAssistant.Api.Models
{
    public class OllamaOptions
    {
        public const string SectionName = "Ollama";
        public string? BaseUrl { get; set; }
        public string? GenerateEndpoint { get; set; }
        public string? Model { get; set; }
    }
}
