using PNet.Framework.Domain.Common;

namespace PNetauthCoreService.Domain.Events;

public class ProcessItemCompletedEvent : BaseEvent
{
    public ProcessItemCompletedEvent(ProcessItem item)
    {
        Item = item;
    }

    public ProcessItem Item { get; }
}
