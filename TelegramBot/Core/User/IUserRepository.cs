namespace TelegramBot.Core.User;

public interface IUserRepository
{
    Task<UserModel?> GetByIdAsync(long id);
    Task<UserModel> CreateOrUpdateAsync(UserModel user);
    Task UpdateLanguageAsync(long userId, string languageCode);
}