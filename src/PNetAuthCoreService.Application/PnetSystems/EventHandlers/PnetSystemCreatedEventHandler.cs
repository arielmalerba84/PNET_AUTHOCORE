using Microsoft.Extensions.Logging;
using PNetAuthCoreService.Application.AuthCore.EventHandlers;
using PNetAuthCoreService.Domain.Events;

namespace PNetAuthCoreService.Application.PnetSystems.EventHandlers
{
    public class PnetSystemCreatedEventHandler : INotificationHandler<PnetSystemCreatedEvent>
    {
        
        private readonly ILogger<PnetSystemCreatedEventHandler> _logger;

        public PnetSystemCreatedEventHandler(ILogger<PnetSystemCreatedEventHandler> logger)
        {
            _logger = logger;
        }

       
        public Task Handle(PnetSystemCreatedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation("PNet-AuthCore Domain Event: {DomainEvent}", notification.GetType().Name);

                return Task.CompletedTask;
        }
    }
}
