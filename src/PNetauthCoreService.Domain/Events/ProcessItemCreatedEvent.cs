using PNet.Framework.Domain.Common;

namespace PNetauthCoreService.Domain.Events;

public class ProcessItemCreatedEvent : BaseEvent
{
    public ProcessItemCreatedEvent(ProcessItem item)
    {
        Item = item;
    }

    public ProcessItem Item { get; }
}
