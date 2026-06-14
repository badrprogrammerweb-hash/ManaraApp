using Manara.Domain.Enums;

namespace Manara.Domain.Entities;

public class Attendance : EntityBase
{
    public int StudentId { get; set; }
    public int ClassId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? ExcuseType { get; set; }
    public string? Notes { get; set; }
    public int? RecordedByUserId { get; set; }

    public Student Student { get; set; } = null!;
    public Class Class { get; set; } = null!;
    public User? RecordedBy { get; set; }
}
