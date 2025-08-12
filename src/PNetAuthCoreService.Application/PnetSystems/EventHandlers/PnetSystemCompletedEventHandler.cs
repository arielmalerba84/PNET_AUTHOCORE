using Microsoft.Extensions.Logging;
using PNetAuthCoreService.Application.AuthCore.EventHandlers;
using PNetAuthCoreService.Domain.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.EventHandlers
{
    public class PnetSystemCompletedEventHandler : INotificationHandler<PnetSystemCreatedEvent>
    {

        private readonly ILogger<PnetSystemCompletedEventHandler> _logger;

        public PnetSystemCompletedEventHandler(ILogger<PnetSystemCompletedEventHandler> logger)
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
