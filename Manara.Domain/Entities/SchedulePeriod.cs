namespace Manara.Domain.Entities;

public class SchedulePeriod : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool IsBreak { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = [];
}
