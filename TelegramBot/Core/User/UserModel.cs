namespace TelegramBot.Core.User;

public class UserModel
{
    public long Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = "en";
    public DateTime CreatedAt { get; set; }
    public DateTime LastActivityAt { get; set; }
}