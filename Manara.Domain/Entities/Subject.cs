namespace Manara.Domain.Entities;

public class Subject : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public int? GradeLevelId { get; set; }

    public GradeLevel? GradeLevel { get; set; }
    public ICollection<TeacherSubjectClass> TeacherSubjectClasses { get; set; } = [];
    public ICollection<Mark> Marks { get; set; } = [];
    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = [];
}
