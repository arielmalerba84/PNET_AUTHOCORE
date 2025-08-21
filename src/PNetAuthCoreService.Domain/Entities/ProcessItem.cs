using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;

namespace PNetAuthCoreService.Domain.Entities;

public class ProcessItem : BaseEntity, ISoftDeletable
{
<<<<<<< HEAD
   // public int Id { get; set; }
=======
>>>>>>> develop
    public string Origin {get; set; } = string.Empty;
    public string ProcessDescription { get; set; } = string.Empty;
    public int PGR_Status { get; set; } // 0: Pending, 1: In Progress, 2: Completed, 3: Failed
    public int Centralized_Status { get; set; } // 0: Pending, 1: In Progress, 2: Completed, 3: Failed
    public TimeSpan StartTime { get; set; } 
    public TimeSpan? EndTime { get; set; } 
    public int PGR_TRX_Amount { get; set; } 
    public int Centralized_TRX_Amount { get; set; }

    public string Note { get; set; } = string.Empty;

    public PriorityLevel Priority { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }


    private bool _done;
    public bool Done
    {
        get => _done;
        set
        {
            if (value && !_done)
            {
                AddDomainEvent(new ProcessItemCompletedEvent(this));
            }

            _done = value;
        }
    }

    public bool IsDeleted { get; set; }
}
