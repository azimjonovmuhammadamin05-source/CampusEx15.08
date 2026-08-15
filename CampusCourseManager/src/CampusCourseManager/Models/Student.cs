using System.ComponentModel.DataAnnotations;

namespace CampusCourseManager.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Full name cannot be blank.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enrollment date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Enrollment Date")]
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;

    public List<Enrollment> Enrollments { get; set; } = new();
}
