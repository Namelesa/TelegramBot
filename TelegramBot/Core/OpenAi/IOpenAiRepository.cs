namespace TelegramBot.Core.OpenAi;

public interface IOpenAiRepository
{
    Task<string> GetResponseAsync(string message, string languageCode);
}