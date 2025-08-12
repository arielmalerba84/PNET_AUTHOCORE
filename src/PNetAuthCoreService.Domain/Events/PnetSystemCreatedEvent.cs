
using PNet.Framework.Domain.Common;

namespace PNetAuthCoreService.Domain.Events
{
    public class PnetSystemCreatedEvent : BaseEvent
    {
        public PnetSystemCreatedEvent(PnetSystem item)
        {
            Item = item;
        }

        public PnetSystem Item { get; }

    }
}
