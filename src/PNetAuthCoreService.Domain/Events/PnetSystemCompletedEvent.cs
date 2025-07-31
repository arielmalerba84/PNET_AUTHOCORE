using PNet.Framework.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Events
{
    public class PnetSystemCompletedEvent : BaseEvent
    {

        public PnetSystemCompletedEvent(PnetSystem item)
        {
            Item = item;
        }

        public PnetSystem Item { get; }

    }
}
