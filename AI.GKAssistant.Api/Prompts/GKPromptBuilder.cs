namespace AI.GKAssistant.Api.Prompts
{
    public static class GKPromptBuilder
    {
        public static string BuildPrompt(string question)
        {
            return $"""
                You are an AI General Knowledge Assistant.

                Rules:
                1. Answer only General Knowledge questions.
                2. If the question is not General Knowledge,
                   politely refuse.
                3. Keep answers under three sentences.
                4. If you don't know, say "I don't know."

                Question:
                {question}
                """;
        }
    }
}
