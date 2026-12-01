using System.Text.Json.Serialization;

namespace AI.GKAssistant.Api.Models
{
    public class GeminiMessage
    {
        [JsonPropertyName("role")]
        public required string Role { get; set; }

        [JsonPropertyName("content")]
        public required string Content { get; set; }
    }
}
