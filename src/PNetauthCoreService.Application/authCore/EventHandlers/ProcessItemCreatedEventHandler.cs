using Microsoft.Extensions.Logging;
using PNetauthCoreService.Domain.Events;

namespace PNetauthCore.Application.TodoItems.EventHandlers;

public class ProcessItemCreatedEventHandler : INotificationHandler<ProcessItemCreatedEvent>
{
    private readonly ILogger<ProcessItemCreatedEventHandler> _logger;

    public ProcessItemCreatedEventHandler(ILogger<ProcessItemCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProcessItemCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("PNet-authCore Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
