using PNet.Framework.Domain.Common;

namespace PNetauthCoreService.Domain.Events;

public class ProcessItemDeletedEvent : BaseEvent
{
    public ProcessItemDeletedEvent(ProcessItem item)
    {
        Item = item;
    }

    public ProcessItem Item { get; }
}
