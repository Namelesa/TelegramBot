namespace TelegramBot.Application.Info;

public interface IInformationGetter
{
    string GetDeveloperInfo(string languageCode);
    string GetTechStackInfo(string languageCode);
    string GetContactsInfo(string languageCode);
}