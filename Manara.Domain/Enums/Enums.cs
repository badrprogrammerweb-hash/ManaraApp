namespace Manara.Domain.Enums;

public enum UserRole
{
    Admin = 1,
    Teacher = 2,
    Accountant = 3,
    Secretary = 4
}

public enum StudentStatus
{
    Active = 1,
    Withdrawn = 2,
    Transferred = 3
}

public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    Late = 3
}

public enum TeacherStatus
{
    Active = 1,
    OnLeave = 2,
    Suspended = 3
}

public enum PaymentStatus
{
    Paid = 1,
    Partial = 2,
    Unpaid = 3
}

public enum WeekDay
{
    Sunday = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 3,
    Thursday = 4
}
