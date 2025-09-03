namespace TelegramBot.Application.Info;

public class InformationGetter : IInformationGetter
{
    public string GetDeveloperInfo(string languageCode)
        {
            return languageCode switch
            {
                "uk" => @"<b>👨‍💻 Про розробника</b>

Привіт! Мене звати <b>Максим Білик</b>
Група ІО-22

🎓 <b>Спеціальність:</b> Full-Stack .NET розробник
🌟 <b>Спеціалізація:</b> Веб-додатки, API",

                "es" => @"<b>👨‍💻 Sobre el desarrollador</b>

¡Hola! Me llamo <b>Maxim Bilyk</b>
Grupo IO-22

🎓 <b>Especialidad:</b> Desarrollador Full-Stack .NET
🌟 <b>Especialización:</b> Aplicaciones web, APIs",

                _ => @"<b>👨‍💻 About Developer</b>

Hi! My name is <b>Maxim Bilyk</b>
Group IO-22"
            };
        }
        public string GetTechStackInfo(string languageCode)
        {
            return languageCode switch
            {
                "uk" => @"<b>🛠️ Технологічний стек цього бота</b>

<b>Backend:</b>
• C# .NET 8
• ASP.NET Core Web API

<b>Telegram:</b>
• Telegram.Bot library
• Long Polling
• Inline клавіатури

<b>AI Integration:</b>
• Groq API (Llama 3.1)
• OpenAI-сумісний API
• Підтримка багатьох мов

<b>Архітектура:</b>
• Clean Architecture
• Repository Pattern
• Dependency Injection
• Локалізація (i18n)

<b>Deployment:</b>
• Docker containerization
• Cloud-ready (Azure/AWS)",

                "es" => @"<b>🛠️ Stack tecnológico de este bot</b>

<b>Backend:</b>
• C# .NET 8
• ASP.NET Core Web API

<b>Telegram:</b>
• Biblioteca Telegram.Bot
• Long Polling
• Teclados inline

<b>Integración AI:</b>
• Groq API (Llama 3.1)
• API compatible con OpenAI
• Soporte multiidioma

<b>Arquitectura:</b>
• Clean Architecture
• Repository Pattern
• Dependency Injection
• Localización (i18n)

<b>Despliegue:</b>
• Contenedorización Docker
• Cloud-ready (Azure/AWS)",

                _ => @"<b>🛠️ Tech Stack of This Bot</b>

<b>Backend:</b>
• C# .NET 8
• ASP.NET Core Web API

<b>Telegram:</b>
• Telegram.Bot library
• Long Polling
• Inline keyboards

<b>AI Integration:</b>
• Groq API (Llama 3.1)
• OpenAI-compatible API
• Multi-language support

<b>Architecture:</b>
• Clean Architecture
• Repository Pattern
• Dependency Injection
• Localization (i18n)

<b>Deployment:</b>
• Docker containerization
• Cloud-ready (Azure/AWS)"
            };
        }
        public string GetContactsInfo(string languageCode)
        {
            return languageCode switch
            {
                "uk" => @"<b>📞 Контакти</b>

<b>Телефон:</b> +380661536672
<b>Email:</b> pdo090318@gmail.com
<b>Telegram:</b> @IIIqwertyII",

                "es" => @"<b>📞 Contactos</b>

<b>Teléfono:</b> +380661536672
<b>Email:</b> pdo090318@gmail.com
<b>Telegram:</b> @IIIqwertyII",

                _ => @"<b>📞 Contacts</b>

<b>Phone:</b> +380661536672
<b>Email:</b> pdo090318@gmail.com
<b>Telegram:</b> @IIIqwertyII"
            };
        }
}