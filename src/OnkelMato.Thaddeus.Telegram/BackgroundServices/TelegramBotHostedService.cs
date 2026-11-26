using Microsoft.Extensions.Options;
using OnkelMato.Thaddeus.Telegram.Config;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Thaddeus.Application.Bot;

namespace OnkelMato.Thaddeus.Telegram.BackgroundServices;

/// <summary>Hosts the Telegram transport and delegates message handling to the application layer.</summary>
public sealed class TelegramBotHostedService(
    IOptions<TelegramBotOptions> options,
    BotCommandHandler commandHandler,
    ILogger<TelegramBotHostedService> logger) : IHostedService
{
    private TelegramBotClient? _bot;
    private readonly CancellationTokenSource _lifetime = new();

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.Value.TelegramBotToken))
        {
            logger.LogWarning("Telegram bot token is not configured; the bot will not start.");
            return;
        }

        var bot = _bot = new TelegramBotClient(new TelegramBotClientOptions(options.Value.TelegramBotToken));
        bot.OnMessage += async (message, updateType) =>
        {
            if (updateType != UpdateType.Message || string.IsNullOrWhiteSpace(message.Text)) return;
            try
            {
                var reply = await commandHandler.HandleAsync(message.Chat.Id.ToString(), message.Text, _lifetime.Token);
                if (reply is not null) await bot.SendMessage(message.Chat.Id, reply, ParseMode.Html, cancellationToken: _lifetime.Token);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to process a Telegram message for chat {ChatId}.", message.Chat.Id);
                await bot.SendMessage(message.Chat.Id, "Fehler: " + exception.Message, cancellationToken: _lifetime.Token);
            }
        };

        var me = await bot.GetMe(cancellationToken);
        logger.LogInformation("Telegram bot started as {BotName} ({BotId}).", me.FirstName, me.Id);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _lifetime.Cancel();
        _bot = null;
        return Task.CompletedTask;
    }
}
