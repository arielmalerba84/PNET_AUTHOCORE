using PNet.Framework.Domain.Common;

namespace PNetAuthCoreService.Domain.Events;

public class ProcessItemCreatedEvent : BaseEvent
{
    public ProcessItemCreatedEvent(ProcessItem item)
    {
        Item = item;
    }

    public ProcessItem Item { get; }
}
