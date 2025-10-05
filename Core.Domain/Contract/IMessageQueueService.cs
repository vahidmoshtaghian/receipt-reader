using Core.Domain.EnumType;

namespace Core.Domain.Contract;

public interface IMessageQueueService
{
    Task Send(MessageQueueType messageQueue, object message, CancellationToken cancellationToken = default);

    Task ReadyToReceive(MessageQueueType messageQueue, Func<string, Task> onReceiveMessage,
        CancellationToken cancellationToken = default);
}