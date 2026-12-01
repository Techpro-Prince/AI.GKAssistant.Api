using System.Text.Json.Serialization;

namespace AI.GKAssistant.Api.Models
{
    public class GeminiRequest
    {
        [JsonPropertyName("model")]
        public required string Model { get; set; }

        [JsonPropertyName("messages")]
        public required List<GeminiMessage> Messages { get; set; }

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;
    }
}
