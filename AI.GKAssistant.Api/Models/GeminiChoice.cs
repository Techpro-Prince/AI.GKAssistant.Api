using System.Text.Json.Serialization;

namespace AI.GKAssistant.Api.Models
{
    public class GeminiChoice
    {
        [JsonPropertyName("message")]
        public GeminiMessage? Message { get; set; }

        [JsonPropertyName("finish_reason")]
        public string? FinishReason { get; set; }
    }
}
