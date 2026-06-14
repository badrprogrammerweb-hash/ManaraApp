namespace Manara.Domain.Entities;

public class SchoolSettings : EntityBase
{
    public string SchoolName { get; set; } = string.Empty;
    public int? CurrentAcademicYearId { get; set; }
    public string? OfficialPhone { get; set; }
    public string? LogoPath { get; set; }

    public AcademicYear? CurrentAcademicYear { get; set; }
}
