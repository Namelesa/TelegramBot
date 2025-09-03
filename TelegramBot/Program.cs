using Telegram.Bot;
using TelegramBot.Application.BotBackground;
using TelegramBot.Application.Info;
using TelegramBot.Application.TelegramBot;
using TelegramBot.Core.Localization;
using TelegramBot.Core.OpenAi;
using TelegramBot.Core.User;
using TelegramBot.Infrastructure.Localization;
using TelegramBot.Infrastructure.OpenAi;
using TelegramBot.Persistence.User;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

builder.Services.AddSingleton<ITelegramBotClient>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var token = configuration["TelegramBot:Token"] ?? 
                throw new InvalidOperationException("Telegram bot token not configured");
    return new TelegramBotClient(token);
});

builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<ILocalizationRepository, LocalizationService>();
builder.Services.AddSingleton<IInformationGetter, InformationGetter>();
builder.Services.AddScoped<IOpenAiRepository, GroqService>();
builder.Services.AddScoped<BotService>();

builder.Services.AddHostedService<BotBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();

app.MapGet("/", () => "Telegram Bot is running!");

app.Run();