namespace TelegramBot.Core.Localization;

public interface ILocalizationRepository
{
    string GetString(string key, string languageCode);
}