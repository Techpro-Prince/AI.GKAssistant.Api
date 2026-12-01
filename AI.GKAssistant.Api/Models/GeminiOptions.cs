namespace AI.GKAssistant.Api.Models
{
    public class GeminiOptions
    {
        public const string SectionName = "Gemini";
        public string? BaseUrl { get; set; }
        public string? ChatEndpoint { get; set; }
        public string? ApiKey { get; set; }
        public string? Model { get; set; }
    }
}
