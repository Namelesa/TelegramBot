using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using TelegramBot.Application.Info;
using TelegramBot.Core.Localization;
using TelegramBot.Core.OpenAi;
using TelegramBot.Core.User;

namespace TelegramBot.Application.TelegramBot
{
    public class BotService(
        ITelegramBotClient botClient,
        IUserRepository userRepository,
        IOpenAiRepository chatGptService,
        ILocalizationRepository localizationService,
        IInformationGetter informationGetter)
    {
        public async Task HandleUpdateAsync(Update update)
        {
            try
            {
                switch (update.Type)
                {
                    case UpdateType.Message:
                        await HandleMessageAsync(update.Message!);
                        break;
                    case UpdateType.CallbackQuery:
                        await HandleCallbackQueryAsync(update.CallbackQuery!);
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling update: {ex.Message}");
            }
        }
        private async Task HandleMessageAsync(Message message)
        {
            if (message.From == null) return;

            var user = await GetOrCreateUserAsync(message.From);

            if (message.Text?.StartsWith("/") == true)
            {
                await HandleCommandAsync(message, user);
            }
            else
            {
                await HandleTextMessageAsync(message, user);
            }
        }
        private async Task HandleCommandAsync(Message message, UserModel user)
        {
            var command = message.Text?.Split(' ')[0].ToLower();
            switch (command)
            {
                case "/start":
                    await SendWelcomeMessageAsync(message.Chat.Id, user.LanguageCode);
                    break;
                case "/menu":
                    await SendMainMenuAsync(message.Chat.Id, user.LanguageCode);
                    break;
                case "/language":
                    await SendLanguageMenuAsync(message.Chat.Id, user.LanguageCode);
                    break;
                case "/help":
                    await SendHelpMessageAsync(message.Chat.Id, user.LanguageCode);
                    break;
                case "/about":
                    await SendDeveloperInfoAsync(message.Chat.Id, user.LanguageCode);
                    break;
                case "/tech":
                    await SendTechStackAsync(message.Chat.Id, user.LanguageCode);
                    break;
            }
        }
        private async Task HandleTextMessageAsync(Message message, UserModel user)
        {
            if (string.IsNullOrWhiteSpace(message.Text)) return;

            try
            {
                var response = await chatGptService.GetResponseAsync(message.Text, user.LanguageCode);
                await botClient.SendMessage(message.Chat.Id, response);
            }
            catch (Exception ex)
            {
                var errorMessage = localizationService.GetString("error_processing", user.LanguageCode);
                await botClient.SendMessage(message.Chat.Id, errorMessage);
                Console.WriteLine($"ChatGPT Error: {ex.Message}");
            }
        }
        private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery)
        {
            if (callbackQuery.Data == null) return;

            var user = await GetOrCreateUserAsync(callbackQuery.From);

            switch (callbackQuery.Data)
            {
                case "show_language_menu":
                    await SendLanguageMenuAsync(callbackQuery.Message!.Chat.Id, user.LanguageCode);
                    break;
                case "show_help":
                    await SendHelpMessageAsync(callbackQuery.Message!.Chat.Id, user.LanguageCode);
                    break;
                case "show_developer_info":
                    await SendDeveloperInfoAsync(callbackQuery.Message!.Chat.Id, user.LanguageCode);
                    break;
                case "show_tech_stack":
                    await SendTechStackAsync(callbackQuery.Message!.Chat.Id, user.LanguageCode);
                    break;
                case "show_contacts":
                    await SendContactsAsync(callbackQuery.Message!.Chat.Id, user.LanguageCode);
                    break;
                case "back_to_menu":
                    await SendMainMenuAsync(callbackQuery.Message!.Chat.Id, user.LanguageCode);
                    break;
                case var data when data.StartsWith("lang_"):
                    var languageCode = data.Replace("lang_", "");
                    await userRepository.UpdateLanguageAsync(user.Id, languageCode);
                    
                    var successMessage = localizationService.GetString("language_changed", languageCode);
                    await botClient.EditMessageText(
                        callbackQuery.Message!.Chat.Id,
                        callbackQuery.Message.MessageId,
                        successMessage);
                    
                    await Task.Delay(2000);
                    await SendMainMenuAsync(callbackQuery.Message.Chat.Id, languageCode);
                    break;
            }

            await botClient.AnswerCallbackQuery(callbackQuery.Id);
        }
        private async Task<UserModel> GetOrCreateUserAsync(User telegramUser)
        {
            var user = await userRepository.GetByIdAsync(telegramUser.Id);

            if (user == null)
            {
                user = new UserModel
                {
                    Id = telegramUser.Id,
                    FirstName = telegramUser.FirstName,
                    LastName = telegramUser.LastName ?? string.Empty,
                    Username = telegramUser.Username ?? string.Empty,
                    LanguageCode = telegramUser.LanguageCode ?? "en",
                    CreatedAt = DateTime.UtcNow,
                    LastActivityAt = DateTime.UtcNow
                };

                user = await userRepository.CreateOrUpdateAsync(user);
            }
            else
            {
                user.LastActivityAt = DateTime.UtcNow;
                await userRepository.CreateOrUpdateAsync(user);
            }

            return user;
        }
        private async Task SendWelcomeMessageAsync(long chatId, string languageCode)
        {
            var welcomeMessage = localizationService.GetString("welcome", languageCode);
            var keyboard = GetMainMenuKeyboard(languageCode);

            await botClient.SendMessage(
                chatId,
                welcomeMessage,
                replyMarkup: keyboard);
        }
        private async Task SendMainMenuAsync(long chatId, string languageCode)
        {
            var menuMessage = localizationService.GetString("main_menu", languageCode);
            var keyboard = GetMainMenuKeyboard(languageCode);

            await botClient.SendMessage(
                chatId,
                menuMessage,
                replyMarkup: keyboard);
        }
        private async Task SendLanguageMenuAsync(long chatId, string languageCode)
        {
            var languageMessage = localizationService.GetString("choose_language", languageCode);
            var keyboard = GetLanguageKeyboard();

            await botClient.SendMessage(
                chatId,
                languageMessage,
                replyMarkup: keyboard);
        }
        private async Task SendHelpMessageAsync(long chatId, string languageCode)
        {
            var helpMessage = localizationService.GetString("help", languageCode);
            var keyboard = GetBackToMenuKeyboard(languageCode);
            
            await botClient.SendMessage(
                chatId, 
                helpMessage, 
                replyMarkup: keyboard);
        }
        private async Task SendDeveloperInfoAsync(long chatId, string languageCode)
        {
            var developerInfo = informationGetter.GetDeveloperInfo(languageCode);
            var keyboard = GetBackToMenuKeyboard(languageCode);

            await botClient.SendMessage(
                chatId,
                developerInfo,
                parseMode: ParseMode.Html,
                replyMarkup: keyboard);
        }
        private async Task SendTechStackAsync(long chatId, string languageCode)
        {
            var techStackInfo = informationGetter.GetTechStackInfo(languageCode);
            var keyboard = GetBackToMenuKeyboard(languageCode);

            await botClient.SendMessage(
                chatId,
                techStackInfo,
                parseMode: ParseMode.Html,
                replyMarkup: keyboard);
        }
        private async Task SendContactsAsync(long chatId, string languageCode)
        {
            var contactsInfo = informationGetter.GetContactsInfo(languageCode);
            var keyboard = GetBackToMenuKeyboard(languageCode);

            await botClient.SendMessage(
                chatId,
                contactsInfo,
                parseMode: ParseMode.Html,
                replyMarkup: keyboard);
        }
        private InlineKeyboardMarkup GetMainMenuKeyboard(string languageCode)
        {
            return new InlineKeyboardMarkup(new[]
            {
                [
                    InlineKeyboardButton.WithCallbackData("👤 " + localizationService.GetString("btn_developer", languageCode), "show_developer_info"),
                    InlineKeyboardButton.WithCallbackData("💻 " + localizationService.GetString("btn_tech_stack", languageCode), "show_tech_stack")
                ],
                [
                    InlineKeyboardButton.WithCallbackData("📞 " + localizationService.GetString("btn_contacts", languageCode), "show_contacts"),
                    InlineKeyboardButton.WithCallbackData("🤖 ChatGPT", "show_help")
                ],
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🌐 " + localizationService.GetString("btn_language", languageCode), "show_language_menu")
                }
            });
        }
        private static InlineKeyboardMarkup GetLanguageKeyboard()
        {
            var buttons = new List<InlineKeyboardButton[]>
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🇺🇸 English", "lang_en"),
                    InlineKeyboardButton.WithCallbackData("🇺🇦 Українська", "lang_uk")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🇪🇸 Español", "lang_es")
                },
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🔙 Back", "back_to_menu")
                }
            };

            return new InlineKeyboardMarkup(buttons);
        }
        private InlineKeyboardMarkup GetBackToMenuKeyboard(string languageCode)
        {
            return new InlineKeyboardMarkup(new[]
            {
                InlineKeyboardButton.WithCallbackData("🔙 " + localizationService.GetString("btn_back", languageCode), "back_to_menu")
            });
        }
    }
}