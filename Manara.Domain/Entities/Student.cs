using Manara.Domain.Enums;

namespace Manara.Domain.Entities;

public class Student : EntityBase
{
    public string StudentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string FamilyName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Nationality { get; set; } = "سعودي";
    public int? ClassId { get; set; }
    public int GuardianId { get; set; }
    public DateOnly EnrollmentDate { get; set; }
    public StudentStatus Status { get; set; } = StudentStatus.Active;
    public string? PhotoPath { get; set; }
    public string? Notes { get; set; }

    public Class? Class { get; set; }
    public Guardian Guardian { get; set; } = null!;
    public ICollection<Attendance> Attendances { get; set; } = [];
    public ICollection<Mark> Marks { get; set; } = [];
    public ICollection<StudentFee> StudentFees { get; set; } = [];

    public string FullName => $"{FirstName} {FatherName} {FamilyName}";
    public string Initials => FullName.Length >= 2 ? FullName[..2] : FullName;
}
