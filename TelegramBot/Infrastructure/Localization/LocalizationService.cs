
using TelegramBot.Core.Localization;

namespace TelegramBot.Infrastructure.Localization;

public class LocalizationService : ILocalizationRepository
{
    private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
    {
        ["en"] = new Dictionary<string, string>
        {
            ["welcome"] = "👋 Welcome to the AI Assistant Bot!\n\nI can help you with various questions and tasks. Choose an option from the menu below:",
            ["main_menu"] = "🏠 Main Menu\n\nChoose what you'd like to do:",
            ["choose_language"] = "🌐 Choose your language:",
            ["help"] = "🤖 AI Assistant Help\n\nI'm an AI-powered bot that can:\n• Answer questions\n• Help with various tasks\n• Provide information\n• Chat in multiple languages\n\nJust send me a message and I'll respond!",
            ["error_processing"] = "❌ Sorry, there was an error processing your request. Please try again.",
            ["language_changed"] = "✅ Language successfully changed to English!",
            ["btn_developer"] = "Developer",
            ["btn_tech_stack"] = "Tech Stack",
            ["btn_contacts"] = "Contacts",
            ["btn_language"] = "Language",
            ["btn_help"] = "Help",
            ["btn_back"] = "Back to Menu"
        },
        ["uk"] = new Dictionary<string, string>
        {
            ["welcome"] = "👋 Вітаю в боті AI Асистент!\n\nЯ можу допомогти з різними питаннями та завданнями. Оберіть опцію з меню нижче:",
            ["main_menu"] = "🏠 Головне меню\n\nОберіть, що ви хочете зробити:",
            ["choose_language"] = "🌐 Оберіть вашу мову:",
            ["help"] = "🤖 Допомога AI Асистента\n\nЯ - бот з штучним інтелектом, який може:\n• Відповідати на питання\n• Допомагати з різними завданнями\n• Надавати інформацію\n• Спілкуватися різними мовами\n\nПросто надішліть мені повідомлення і я відповім!",
            ["error_processing"] = "❌ Вибачте, сталася помилка при обробці вашого запиту. Спробуйте ще раз.",
            ["language_changed"] = "✅ Мову успішно змінено на українську!",
            ["btn_developer"] = "Розробник",
            ["btn_tech_stack"] = "Технології",
            ["btn_contacts"] = "Контакти",
            ["btn_language"] = "Мова",
            ["btn_help"] = "Допомога",
            ["btn_back"] = "Назад в меню"
        },
        ["es"] = new Dictionary<string, string>
        {
            ["welcome"] = "👋 ¡Bienvenido al Bot Asistente IA!\n\nPuedo ayudarte con varias preguntas y tareas. Elige una opción del menú abajo:",
            ["main_menu"] = "🏠 Menú Principal\n\nElige qué te gustaría hacer:",
            ["choose_language"] = "🌐 Elige tu idioma:",
            ["help"] = "🤖 Ayuda del Asistente IA\n\nSoy un bot con inteligencia artificial que puede:\n• Responder preguntas\n• Ayudar con varias tareas\n• Proporcionar información\n• Chatear en múltiples idiomas\n\n¡Solo envíame un mensaje y responderé!",
            ["error_processing"] = "❌ Lo siento, hubo un error procesando tu solicitud. Por favor intenta de nuevo.",
            ["language_changed"] = "✅ ¡Idioma cambiado exitosamente a español!",
            ["btn_developer"] = "Desarrollador",
            ["btn_tech_stack"] = "Tecnologías",
            ["btn_contacts"] = "Contactos",
            ["btn_language"] = "Idioma",
            ["btn_help"] = "Ayuda",
            ["btn_back"] = "Volver al Menú"
        }
    };
    public string GetString(string key, string languageCode)
    {
        if (_translations.TryGetValue(languageCode, out var language) &&
            language.TryGetValue(key, out var translation))
        {
            return translation;
        }
        
        return _translations["en"].GetValueOrDefault(key, key);
    }
}