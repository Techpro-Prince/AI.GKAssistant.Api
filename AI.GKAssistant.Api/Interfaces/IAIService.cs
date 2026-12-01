namespace AI.GKAssistant.Api.Interfaces
{
    public interface IAIService
    {
        Task<string> AskQuestionAsync(string question);
    }
}
