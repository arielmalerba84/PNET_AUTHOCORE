
using PNet.Framework.Domain.Common;

namespace PNetAuthCoreService.Domain.Events
{
    public class PnetSystemCreatedEvent : BaseEvent
    {
        public PnetSystemCreatedEvent(PNetSystem item)
        {
            Item = item;
        }

        public PNetSystem Item { get; }

    }
}
