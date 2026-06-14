using Manara.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Manara.Data;

public class ManaraDbContext : DbContext
{
    public ManaraDbContext(DbContextOptions<ManaraDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<SchoolSettings> SchoolSettings => Set<SchoolSettings>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Term> Terms => Set<Term>();
    public DbSet<GradeLevel> GradeLevels => Set<GradeLevel>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Guardian> Guardians => Set<Guardian>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TeacherSubjectClass> TeacherSubjectClasses => Set<TeacherSubjectClass>();
    public DbSet<SchedulePeriod> SchedulePeriods => Set<SchedulePeriod>();
    public DbSet<ScheduleSlot> ScheduleSlots => Set<ScheduleSlot>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<ExamType> ExamTypes => Set<ExamType>();
    public DbSet<Mark> Marks => Set<Mark>();
    public DbSet<FeeStructure> FeeStructures => Set<FeeStructure>();
    public DbSet<StudentFee> StudentFees => Set<StudentFee>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Term>(e =>
        {
            e.HasOne(t => t.AcademicYear).WithMany(ay => ay.Terms).HasForeignKey(t => t.AcademicYearId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Class>(e =>
        {
            e.HasOne(c => c.GradeLevel).WithMany(g => g.Classes).HasForeignKey(c => c.GradeLevelId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.AcademicYear).WithMany(ay => ay.Classes).HasForeignKey(c => c.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.HomeTeacher).WithMany(t => t.HomeClasses).HasForeignKey(c => c.HomeTeacherId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Student>(e =>
        {
            e.HasIndex(s => s.StudentNumber).IsUnique();
            e.HasOne(s => s.Class).WithMany(c => c.Students).HasForeignKey(s => s.ClassId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(s => s.Guardian).WithMany(g => g.Students).HasForeignKey(s => s.GuardianId).OnDelete(DeleteBehavior.Restrict);
            e.Property(s => s.Status).HasConversion<byte>();
        });

        modelBuilder.Entity<Teacher>(e =>
        {
            e.HasIndex(t => t.EmployeeId).IsUnique();
            e.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.SetNull);
            e.Property(t => t.Status).HasConversion<byte>();
        });

        modelBuilder.Entity<TeacherSubjectClass>(e =>
        {
            e.HasIndex(x => new { x.TeacherId, x.SubjectId, x.ClassId, x.AcademicYearId }).IsUnique();
            e.HasOne(x => x.Teacher).WithMany(t => t.TeacherSubjectClasses).HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Subject).WithMany(s => s.TeacherSubjectClasses).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Class).WithMany(c => c.TeacherSubjectClasses).HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.AcademicYear).WithMany().HasForeignKey(x => x.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ScheduleSlot>(e =>
        {
            e.HasIndex(x => new { x.ClassId, x.PeriodId, x.DayOfWeek, x.AcademicYearId }).IsUnique();
            e.HasOne(x => x.Class).WithMany(c => c.ScheduleSlots).HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Subject).WithMany(s => s.ScheduleSlots).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Teacher).WithMany(t => t.ScheduleSlots).HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Period).WithMany(p => p.ScheduleSlots).HasForeignKey(x => x.PeriodId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.AcademicYear).WithMany().HasForeignKey(x => x.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.DayOfWeek).HasConversion<byte>();
        });

        modelBuilder.Entity<Attendance>(e =>
        {
            e.HasIndex(x => new { x.StudentId, x.Date }).IsUnique();
            e.HasOne(x => x.Student).WithMany(s => s.Attendances).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Class).WithMany().HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.RecordedBy).WithMany().HasForeignKey(x => x.RecordedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.Status).HasConversion<byte>();
        });

        modelBuilder.Entity<Mark>(e =>
        {
            e.HasIndex(x => new { x.StudentId, x.SubjectId, x.ExamTypeId, x.TermId }).IsUnique();
            e.HasOne(x => x.Student).WithMany(s => s.Marks).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Subject).WithMany(s => s.Marks).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ExamType).WithMany(et => et.Marks).HasForeignKey(x => x.ExamTypeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Term).WithMany(t => t.Marks).HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.RecordedBy).WithMany().HasForeignKey(x => x.RecordedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.Score).HasColumnType("decimal(5,2)");
        });

        modelBuilder.Entity<FeeStructure>(e =>
        {
            e.HasOne(f => f.GradeLevel).WithMany(g => g.FeeStructures).HasForeignKey(f => f.GradeLevelId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(f => f.AcademicYear).WithMany().HasForeignKey(f => f.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
            e.Property(f => f.Amount).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<StudentFee>(e =>
        {
            e.HasIndex(x => new { x.StudentId, x.FeeStructureId, x.AcademicYearId }).IsUnique();
            e.HasOne(x => x.Student).WithMany(s => s.StudentFees).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.FeeStructure).WithMany(f => f.StudentFees).HasForeignKey(x => x.FeeStructureId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.AcademicYear).WithMany().HasForeignKey(x => x.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.TotalAmount).HasColumnType("decimal(10,2)");
            e.Property(x => x.Status).HasConversion<byte>();
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.HasOne(p => p.StudentFee).WithMany(sf => sf.Payments).HasForeignKey(p => p.StudentFeeId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.ReceivedBy).WithMany().HasForeignKey(p => p.ReceivedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.Property(p => p.Amount).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<SchoolSettings>(e =>
        {
            e.HasOne(s => s.CurrentAcademicYear).WithMany().HasForeignKey(s => s.CurrentAcademicYearId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
