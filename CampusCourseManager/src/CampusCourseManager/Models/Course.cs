using System.ComponentModel.DataAnnotations;

namespace CampusCourseManager.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Title cannot be blank.")]
    [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Credits are required.")]
    [Range(1, 6, ErrorMessage = "Credits must be between 1 and 6.")]
    public int Credits { get; set; }

    [Required(ErrorMessage = "Instructor name is required.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Instructor name cannot be blank.")]
    [StringLength(100)]
    [Display(Name = "Instructor Name")]
    public string InstructorName { get; set; } = string.Empty;

    public List<Enrollment> Enrollments { get; set; } = new();
}
