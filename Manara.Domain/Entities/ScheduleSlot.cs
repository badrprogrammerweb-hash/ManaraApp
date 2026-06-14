using Manara.Domain.Enums;

namespace Manara.Domain.Entities;

public class ScheduleSlot : EntityBase
{
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int PeriodId { get; set; }
    public WeekDay DayOfWeek { get; set; }
    public int AcademicYearId { get; set; }
    public string? Room { get; set; }

    public Class Class { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public SchedulePeriod Period { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
}
