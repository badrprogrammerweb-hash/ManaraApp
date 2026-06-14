namespace Manara.Domain.Entities;

public class Class : EntityBase
{
    public int GradeLevelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public int? HomeTeacherId { get; set; }

    public GradeLevel GradeLevel { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
    public Teacher? HomeTeacher { get; set; }
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = [];
    public ICollection<TeacherSubjectClass> TeacherSubjectClasses { get; set; } = [];
}
