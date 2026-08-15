using CampusCourseManager.Models;

namespace CampusCourseManager.Data;

/// <summary>
/// Adds the demonstration data required by the application. Each collection is
/// seeded independently so a partially populated database is completed safely.
/// </summary>
public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        var studentSeeds = new[]
        {
            new Student { FullName = "Amina Yusupova", Email = "amina.yusupova@example.com", EnrollmentDate = DateTime.Today.AddMonths(-6) },
            new Student { FullName = "Bekzod Karimov", Email = "bekzod.karimov@example.com", EnrollmentDate = DateTime.Today.AddMonths(-5) },
            new Student { FullName = "Charos Rakhimova", Email = "charos.rakhimova@example.com", EnrollmentDate = DateTime.Today.AddMonths(-3) },
            new Student { FullName = "Davron Nazarov", Email = "davron.nazarov@example.com", EnrollmentDate = DateTime.Today.AddMonths(-1) }
        };

        var existingEmails = context.Students
            .Select(student => student.Email)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missingStudents = studentSeeds
            .Where(student => !existingEmails.Contains(student.Email))
            .ToList();

        if (missingStudents.Count > 0)
        {
            context.Students.AddRange(missingStudents);
            context.SaveChanges();
        }

        var courseSeeds = new[]
        {
            new Course { Title = "Introduction to ASP.NET Core", Credits = 4, InstructorName = "Dr. Olim Sattorov" },
            new Course { Title = "Database Systems with EF Core", Credits = 3, InstructorName = "Dr. Nilufar Ergasheva" },
            new Course { Title = "Web UI Frameworks", Credits = 5, InstructorName = "Dr. Sherzod Aliyev" },
            new Course { Title = "Software Engineering Practices", Credits = 3, InstructorName = "Dr. Malika Yusupova" }
        };

        var existingTitles = context.Courses
            .Select(course => course.Title)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missingCourses = courseSeeds
            .Where(course => !existingTitles.Contains(course.Title))
            .ToList();

        if (missingCourses.Count > 0)
        {
            context.Courses.AddRange(missingCourses);
            context.SaveChanges();
        }

        var studentsByEmail = context.Students
            .ToList()
            .ToDictionary(student => student.Email, StringComparer.OrdinalIgnoreCase);
        var coursesByTitle = context.Courses
            .ToList()
            .ToDictionary(course => course.Title, StringComparer.OrdinalIgnoreCase);
        var existingEnrollments = context.Enrollments
            .Select(enrollment => new { enrollment.StudentId, enrollment.CourseId })
            .ToList()
            .Select(enrollment => (enrollment.StudentId, enrollment.CourseId))
            .ToHashSet();

        var enrollmentSeeds = new[]
        {
            new EnrollmentSeed("amina.yusupova@example.com", "Introduction to ASP.NET Core", "A", DateTime.Today.AddMonths(-5)),
            new EnrollmentSeed("amina.yusupova@example.com", "Database Systems with EF Core", "B", DateTime.Today.AddMonths(-4)),
            new EnrollmentSeed("bekzod.karimov@example.com", "Introduction to ASP.NET Core", "Not graded", DateTime.Today.AddMonths(-2)),
            new EnrollmentSeed("charos.rakhimova@example.com", "Web UI Frameworks", "Not graded", DateTime.Today.AddDays(-10)),
            new EnrollmentSeed("davron.nazarov@example.com", "Software Engineering Practices", "Not graded", DateTime.Today.AddDays(-3))
        };

        var missingEnrollments = new List<Enrollment>();
        foreach (var seed in enrollmentSeeds)
        {
            if (!studentsByEmail.TryGetValue(seed.StudentEmail, out var student) ||
                !coursesByTitle.TryGetValue(seed.CourseTitle, out var course) ||
                existingEnrollments.Contains((student.Id, course.Id)))
            {
                continue;
            }

            missingEnrollments.Add(new Enrollment
            {
                StudentId = student.Id,
                CourseId = course.Id,
                Grade = seed.Grade,
                EnrolledOn = seed.EnrolledOn
            });
            existingEnrollments.Add((student.Id, course.Id));
        }

        if (missingEnrollments.Count > 0)
        {
            context.Enrollments.AddRange(missingEnrollments);
            context.SaveChanges();
        }
    }

    private sealed record EnrollmentSeed(string StudentEmail, string CourseTitle, string Grade, DateTime EnrolledOn);
}
