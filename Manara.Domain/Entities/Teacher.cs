using Manara.Domain.Enums;

namespace Manara.Domain.Entities;

public class Teacher : EntityBase
{
    public string EmployeeId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public TeacherStatus Status { get; set; } = TeacherStatus.Active;
    public int? UserId { get; set; }
    public DateOnly HireDate { get; set; }

    public User? User { get; set; }
    public ICollection<Class> HomeClasses { get; set; } = [];
    public ICollection<TeacherSubjectClass> TeacherSubjectClasses { get; set; } = [];
    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = [];

    public string Initials => FullName.Length >= 2 ? FullName[..2] : FullName;
}
