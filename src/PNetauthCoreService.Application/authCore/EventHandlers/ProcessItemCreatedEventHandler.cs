using Microsoft.Extensions.Logging;
using PNetAuthCoreService.Domain.Events;

namespace PNetAuthCore.Application.TodoItems.EventHandlers;

public class ProcessItemCreatedEventHandler : INotificationHandler<ProcessItemCreatedEvent>
{
    private readonly ILogger<ProcessItemCreatedEventHandler> _logger;

    public ProcessItemCreatedEventHandler(ILogger<ProcessItemCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProcessItemCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("PNet-AuthCore Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
