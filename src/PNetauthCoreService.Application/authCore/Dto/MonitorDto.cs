namespace PNetauthCoreService.Application.authCore.Dto;

public class MonitorDto
{
    public int Id { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string ProcessDescription { get; set; } = string.Empty;
    public int PGR_Status { get; set; } // 0: Pending, 1: In Progress, 2: Completed, 3: Failed
    public int Centralized_Status { get; set; } // 0: Pending, 1: In Progress, 2: Completed, 3: Failed
    public TimeSpan StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public int PGR_TRX_Amount { get; set; }
    public int Centralized_TRX_Amount { get; set; }
    public string Note { get; set; } = string.Empty;
    public int Priority { get; set; }
    public bool Done { get; init; }
    public DateTime CreatedDate {get; set; }
    public DateTime? ModifiedDate { get; set; }
}
