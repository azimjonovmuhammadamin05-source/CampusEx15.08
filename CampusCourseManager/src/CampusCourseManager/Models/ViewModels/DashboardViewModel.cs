namespace CampusCourseManager.Models.ViewModels;

/// <summary>
/// Strongly-typed model passed to Home/Index.cshtml.
/// Demonstrates the "strongly-typed model" leg of the
/// ViewData / ViewBag / Model trio required for Day 4.
/// </summary>
public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public int TotalCourses { get; set; }
    public int TotalEnrollments { get; set; }
    public List<Enrollment> RecentEnrollments { get; set; } = new();
}
