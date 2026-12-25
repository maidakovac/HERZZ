using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Herzz.Model.Messages;
using Herzz.Model.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Herzz.Worker;

public sealed class EmailConsumer(
    IOptions<RabbitMqOptions> options,
    EmailSender emailSender,
    ILogger<EmailConsumer> logger) : BackgroundService
{
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(8)
    ];

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true
    };

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = options.Value.Host,
            Port = options.Value.Port,
            UserName = options.Value.Username,
            Password = options.Value.Password
        };

        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        connection.ConnectionShutdownAsync += (_, args) =>
        {
            logger.LogWarning("Veza sa RabbitMQ je prekinuta: {Reason}", args.ReplyText);
            return Task.CompletedTask;
        };

        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        await DeclareQueuesAsync(channel, stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, delivery) => HandleAsync(channel, delivery, stoppingToken);
        await channel.BasicConsumeAsync(QueueNames.Email, autoAck: false, consumer, stoppingToken);

        logger.LogInformation("Worker sluša red {Queue}", QueueNames.Email);
        await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
    }

    private static async Task DeclareQueuesAsync(IChannel channel, CancellationToken cancellationToken)
    {
        await channel.QueueDeclareAsync(
            queue: QueueNames.EmailDeadLetter,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: QueueNames.Email,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = string.Empty,
                ["x-dead-letter-routing-key"] = QueueNames.EmailDeadLetter
            },
            cancellationToken: cancellationToken);
    }

    private async Task HandleAsync(
        IChannel channel, BasicDeliverEventArgs delivery, CancellationToken cancellationToken)
    {
        if (TryReadEmail(delivery, out var email)
            && await TrySendWithRetryAsync(email, cancellationToken))
        {
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
            return;
        }

        await channel.BasicNackAsync(
            delivery.DeliveryTag, multiple: false, requeue: false, cancellationToken);
    }

    private bool TryReadEmail(
        BasicDeliverEventArgs delivery,
        [NotNullWhen(true)] out EmailMessage? email)
    {
        try
        {
            email = JsonSerializer.Deserialize<EmailMessage>(delivery.Body.Span, JsonOptions);
            if (email is not null)
            {
                return true;
            }

            logger.LogError("Primljena je prazna email poruka; premještena je u {Queue}",
                QueueNames.EmailDeadLetter);
        }
        catch (JsonException exception)
        {
            email = null;
            logger.LogError(exception, "Email poruka nije u ispravnom formatu; premještena je u {Queue}",
                QueueNames.EmailDeadLetter);
        }

        return false;
    }

    private async Task<bool> TrySendWithRetryAsync(EmailMessage email, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                await emailSender.SendAsync(email, cancellationToken);
                logger.LogInformation("Email \"{Subject}\" je poslan na {Recipient}", email.Subject, email.To);
                return true;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                if (attempt == RetryDelays.Length)
                {
                    logger.LogError(exception,
                        "Email \"{Subject}\" za {Recipient} nije poslan nakon {Attempts} pokušaja; premješten je u {Queue}",
                        email.Subject, email.To, attempt + 1, QueueNames.EmailDeadLetter);
                    return false;
                }

                logger.LogWarning(exception,
                    "Slanje emaila na {Recipient} nije uspjelo; novi pokušaj za {Delay}",
                    email.To, RetryDelays[attempt]);
                await Task.Delay(RetryDelays[attempt], cancellationToken);
            }
        }
    }
}
