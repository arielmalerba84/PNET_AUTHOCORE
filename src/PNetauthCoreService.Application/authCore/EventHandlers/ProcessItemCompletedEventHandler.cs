using Microsoft.Extensions.Logging;
using PNetAuthCoreService.Domain.Events;

namespace PNetAuthCoreService.Application.AuthCore.EventHandlers;

public class ProcessItemCompletedEventHandler : INotificationHandler<ProcessItemCompletedEvent>
{
    private readonly ILogger<ProcessItemCompletedEventHandler> _logger;

    public ProcessItemCompletedEventHandler(ILogger<ProcessItemCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProcessItemCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("PNet-AuthCore Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
