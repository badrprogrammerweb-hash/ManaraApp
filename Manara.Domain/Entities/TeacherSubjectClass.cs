namespace Manara.Domain.Entities;

public class TeacherSubjectClass : EntityBase
{
    public int TeacherId { get; set; }
    public int SubjectId { get; set; }
    public int ClassId { get; set; }
    public int AcademicYearId { get; set; }

    public Teacher Teacher { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public Class Class { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
}
