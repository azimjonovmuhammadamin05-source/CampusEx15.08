using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCourseManager.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a student.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a student.")]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Please select a course.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
    [Display(Name = "Course")]
    public int CourseId { get; set; }

    [RegularExpression("^(A|B|C|D|F|Not graded)?$", ErrorMessage = "Grade must be A, B, C, D, F, or Not graded.")]
    public string? Grade { get; set; } = "Not graded";

    [Display(Name = "Enrolled On")]
    [DataType(DataType.Date)]
    public DateTime EnrolledOn { get; set; } = DateTime.Today;

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; set; }

    [ForeignKey(nameof(CourseId))]
    public Course? Course { get; set; }
}
