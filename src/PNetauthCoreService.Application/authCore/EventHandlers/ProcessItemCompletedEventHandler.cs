using Microsoft.Extensions.Logging;
using PNetauthCoreService.Domain.Events;

namespace PNetauthCoreService.Application.authCore.EventHandlers;

public class ProcessItemCompletedEventHandler : INotificationHandler<ProcessItemCompletedEvent>
{
    private readonly ILogger<ProcessItemCompletedEventHandler> _logger;

    public ProcessItemCompletedEventHandler(ILogger<ProcessItemCompletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProcessItemCompletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("PNet-authCore Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
