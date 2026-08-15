using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusCourseManager.Models.ViewModels;

/// <summary>
/// ViewModel used by the MVC Enrollments Create/Edit views.
/// Bundles the Enrollment entity together with the dropdown lists
/// needed to render the Student and Course <select> elements.
/// </summary>
public class EnrollmentFormViewModel
{
    public Enrollment Enrollment { get; set; } = new();

    public IEnumerable<SelectListItem> Students { get; set; } = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Courses { get; set; } = new List<SelectListItem>();

    public IEnumerable<string> GradeOptions { get; set; } =
        new List<string> { "Not graded", "A", "B", "C", "D", "F" };
}
