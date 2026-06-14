namespace Manara.Domain.Entities;

public class Term : EntityBase
{
    public int AcademicYearId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }

    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<Mark> Marks { get; set; } = [];
}
