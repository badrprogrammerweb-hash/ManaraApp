using Manara.Domain.Entities;
using Manara.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Manara.Data.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(ManaraDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Roles.AnyAsync())
            await SeedRolesAsync(context);

        if (!await context.Users.AnyAsync())
            await SeedAdminUserAsync(context);

        if (!await context.AcademicYears.AnyAsync())
            await SeedAcademicDataAsync(context);

        if (!await context.SchoolSettings.AnyAsync())
            await SeedSchoolSettingsAsync(context);

        if (!await context.SchedulePeriods.AnyAsync())
            await SeedSchedulePeriodsAsync(context);

        if (!await context.GradeLevels.AnyAsync())
            await SeedGradeLevelsAsync(context);

        await context.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(ManaraDbContext context)
    {
        await context.Roles.AddRangeAsync(
            new Role { Name = "admin", NameAr = "مدير" },
            new Role { Name = "teacher", NameAr = "معلم" },
            new Role { Name = "accountant", NameAr = "محاسب" },
            new Role { Name = "secretary", NameAr = "سكرتير" }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(ManaraDbContext context)
    {
        var adminRole = await context.Roles.FirstAsync(r => r.Name == "admin");
        await context.Users.AddAsync(new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@2024"),
            FullName = "مدير النظام",
            RoleId = adminRole.Id,
            IsActive = true
        });
        await context.SaveChangesAsync();
    }

    private static async Task SeedAcademicDataAsync(ManaraDbContext context)
    {
        var year = new AcademicYear
        {
            Name = "2024-2025",
            StartDate = new DateOnly(2024, 9, 1),
            EndDate = new DateOnly(2025, 6, 30),
            IsCurrent = true
        };
        await context.AcademicYears.AddAsync(year);
        await context.SaveChangesAsync();

        await context.Terms.AddRangeAsync(
            new Term
            {
                AcademicYearId = year.Id,
                Name = "الفصل الدراسي الأول",
                StartDate = new DateOnly(2024, 9, 1),
                EndDate = new DateOnly(2025, 1, 15),
                IsCurrent = false
            },
            new Term
            {
                AcademicYearId = year.Id,
                Name = "الفصل الدراسي الثاني",
                StartDate = new DateOnly(2025, 1, 26),
                EndDate = new DateOnly(2025, 6, 30),
                IsCurrent = true
            }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedSchoolSettingsAsync(ManaraDbContext context)
    {
        var currentYear = await context.AcademicYears.FirstAsync(y => y.IsCurrent);
        await context.SchoolSettings.AddAsync(new SchoolSettings
        {
            SchoolName = "مدرسة الأمل الابتدائية",
            CurrentAcademicYearId = currentYear.Id,
            OfficialPhone = "0112345678"
        });
        await context.SaveChangesAsync();
    }

    private static async Task SeedSchedulePeriodsAsync(ManaraDbContext context)
    {
        await context.SchedulePeriods.AddRangeAsync(
            new SchedulePeriod { Name = "الحصة الأولى", StartTime = new TimeOnly(7, 30), EndTime = new TimeOnly(8, 15), IsBreak = false, DisplayOrder = 1 },
            new SchedulePeriod { Name = "الحصة الثانية", StartTime = new TimeOnly(8, 15), EndTime = new TimeOnly(9, 0), IsBreak = false, DisplayOrder = 2 },
            new SchedulePeriod { Name = "الفسحة الأولى", StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(9, 20), IsBreak = true, DisplayOrder = 3 },
            new SchedulePeriod { Name = "الحصة الثالثة", StartTime = new TimeOnly(9, 20), EndTime = new TimeOnly(10, 5), IsBreak = false, DisplayOrder = 4 },
            new SchedulePeriod { Name = "الحصة الرابعة", StartTime = new TimeOnly(10, 5), EndTime = new TimeOnly(10, 50), IsBreak = false, DisplayOrder = 5 },
            new SchedulePeriod { Name = "الفسحة الثانية", StartTime = new TimeOnly(10, 50), EndTime = new TimeOnly(11, 10), IsBreak = true, DisplayOrder = 6 },
            new SchedulePeriod { Name = "الحصة الخامسة", StartTime = new TimeOnly(11, 10), EndTime = new TimeOnly(11, 55), IsBreak = false, DisplayOrder = 7 },
            new SchedulePeriod { Name = "الحصة السادسة", StartTime = new TimeOnly(11, 55), EndTime = new TimeOnly(12, 40), IsBreak = false, DisplayOrder = 8 }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedGradeLevelsAsync(ManaraDbContext context)
    {
        await context.GradeLevels.AddRangeAsync(
            new GradeLevel { Name = "الصف الأول الابتدائي", ShortName = "الأول", LevelOrder = 1 },
            new GradeLevel { Name = "الصف الثاني الابتدائي", ShortName = "الثاني", LevelOrder = 2 },
            new GradeLevel { Name = "الصف الثالث الابتدائي", ShortName = "الثالث", LevelOrder = 3 },
            new GradeLevel { Name = "الصف الرابع الابتدائي", ShortName = "الرابع", LevelOrder = 4 },
            new GradeLevel { Name = "الصف الخامس الابتدائي", ShortName = "الخامس", LevelOrder = 5 },
            new GradeLevel { Name = "الصف السادس الابتدائي", ShortName = "السادس", LevelOrder = 6 }
        );
        await context.SaveChangesAsync();
    }
}
