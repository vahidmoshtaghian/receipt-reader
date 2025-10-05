using System.Text;
using System.Text.Json;
using Core.Domain.Contract;
using Core.Domain.EnumType;
using Core.Domain.Setting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMqService;

public class RabbitMqService : IMessageQueueService
{
    private readonly ConnectionFactory _factory;
    public Func<string, Task>? OnReceiveMessage;

    public RabbitMqService(RabbitMqConfig config)
    {
        _factory = new()
        {
            HostName = config.Host,
            Port = config.Port,
            UserName = config.UserName,
            Password = config.Password
        };
    }

    public async Task Send(MessageQueueType messageQueue, object message, CancellationToken cancellationToken = default)
    {
        var queueName = messageQueue.ToString();
        await using var connection = await _factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false,
            arguments: null, cancellationToken: cancellationToken);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        await channel.BasicPublishAsync(exchange: string.Empty, routingKey: queueName, body, cancellationToken);
    }

    public async Task ReadyToReceive(MessageQueueType messageQueue, Func<string, Task> onReceiveMessage,
        CancellationToken cancellationToken = default)
    {
        var queueName = messageQueue.ToString();

        await using var connection = await _factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false,
            arguments: null, cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (sender, args) =>
        {
            var message = Encoding.UTF8.GetString(args.Body.ToArray());
            await onReceiveMessage(message);
        };

        await channel.BasicConsumeAsync(queueName, autoAck: true, consumer: consumer, cancellationToken);
    }
}