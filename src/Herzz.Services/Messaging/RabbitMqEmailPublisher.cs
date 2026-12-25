using System.Text.Json;
using Herzz.Model.Messages;
using Herzz.Model.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Herzz.Services.Messaging;

/// <summary>Singleton: jedna veza i jedan kanal za sve poruke. Kanal nije siguran za paralelan rad, pa ga čuva semafor.</summary>
public sealed class RabbitMqEmailPublisher(IOptions<RabbitMqOptions> options) : IEmailPublisher, IAsyncDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private IConnection? _connection;
    private IChannel? _channel;

    public async Task PublishAsync(EmailMessage email, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(email, JsonSerializerOptions.Web);
        var properties = new BasicProperties { Persistent = true, ContentType = "application/json" };

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetChannelAsync(cancellationToken);
            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: QueueNames.Email,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.DisposeAsync();
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _semaphore.Dispose();
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_connection is null)
        {
            var factory = new ConnectionFactory
            {
                HostName = options.Value.Host,
                Port = options.Value.Port,
                UserName = options.Value.Username,
                Password = options.Value.Password
            };
            _connection = await factory.CreateConnectionAsync(cancellationToken);
        }

        if (_channel is not { IsOpen: true })
        {
            var channelOptions = new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true);
            _channel = await _connection.CreateChannelAsync(channelOptions, cancellationToken);
        }

        return _channel;
    }
}
