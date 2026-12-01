using System.Text.Json.Serialization;

namespace AI.GKAssistant.Api.Models
{
    public class GeminiResponse
    {
        [JsonPropertyName("choices")]
        public List<GeminiChoice>? Choices { get; set; }

        // Helper property so your controller/service can read the text easily
        public string? Response => Choices?.FirstOrDefault()?.Message?.Content;
    }
}
