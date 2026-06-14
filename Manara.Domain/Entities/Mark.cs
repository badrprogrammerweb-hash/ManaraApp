namespace Manara.Domain.Entities;

public class Mark : EntityBase
{
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public int ExamTypeId { get; set; }
    public int TermId { get; set; }
    public decimal? Score { get; set; }
    public string? TeacherNotes { get; set; }
    public int? RecordedByUserId { get; set; }

    public Student Student { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public ExamType ExamType { get; set; } = null!;
    public Term Term { get; set; } = null!;
    public User? RecordedBy { get; set; }
}
