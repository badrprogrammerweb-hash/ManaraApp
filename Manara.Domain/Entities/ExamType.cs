namespace Manara.Domain.Entities;

public class ExamType : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public decimal MaxScore { get; set; }
    public int AcademicYearId { get; set; }

    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<Mark> Marks { get; set; } = [];
}
