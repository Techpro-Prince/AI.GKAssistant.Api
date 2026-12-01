namespace AI.GKAssistant.Api.Models
{
    public class OllamaRequest
    {
        public required string Model { get; set; }
        public required string Prompt { get; set; }
        public bool Stream { get; set; }
    }
}
