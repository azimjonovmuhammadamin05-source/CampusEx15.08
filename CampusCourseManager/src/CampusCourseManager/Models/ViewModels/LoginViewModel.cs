using System.ComponentModel.DataAnnotations;

namespace CampusCourseManager.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Username cannot be blank.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
