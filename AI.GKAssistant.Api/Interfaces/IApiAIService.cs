namespace AI.GKAssistant.Api.Interfaces
{
    public interface IApiAIService
    {
        Task<string> AskGeminiQuestionAsync(string question, CancellationToken cancellationToken = default);
    }
}
