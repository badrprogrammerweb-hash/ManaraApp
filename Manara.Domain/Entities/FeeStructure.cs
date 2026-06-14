namespace Manara.Domain.Entities;

public class FeeStructure : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int? GradeLevelId { get; set; }
    public int AcademicYearId { get; set; }

    public GradeLevel? GradeLevel { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<StudentFee> StudentFees { get; set; } = [];
}
