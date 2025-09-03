using TelegramBot.Core.User;

namespace TelegramBot.Persistence.User;

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<long, UserModel> _users = new();

    public async Task<UserModel?> GetByIdAsync(long id)
    {
        _users.TryGetValue(id, out var user);
        return user;
    }

    public Task<UserModel> CreateOrUpdateAsync(UserModel user)
    {
        _users[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task UpdateLanguageAsync(long userId, string languageCode)
    {
        if (!_users.TryGetValue(userId, out var user)) return Task.CompletedTask;
        user.LanguageCode = languageCode;
        _users[userId] = user;
        return Task.CompletedTask;
    }
}