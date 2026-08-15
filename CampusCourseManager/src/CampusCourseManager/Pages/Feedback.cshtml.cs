using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusCourseManager.Pages;

/// <summary>
/// Day 1 requirement: a simple contact/feedback form (no DB needed) that
/// handles OnPost() and shows a "Thank you" message, with data validation.
/// </summary>
public class FeedbackModel : PageModel
{
    [BindProperty]
    public FeedbackInput Input { get; set; } = new();

    public bool Submitted { get; set; }

    public void OnGet()
    {
        Submitted = false;
    }

    public IActionResult OnPost()
    {
        Input.Name = Input.Name?.Trim() ?? string.Empty;
        Input.Email = Input.Email?.Trim() ?? string.Empty;
        Input.Message = Input.Message?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            Submitted = false;
            return Page();
        }

        // No database involved on purpose (Day 1 scope) — just acknowledge receipt.
        Submitted = true;
        ModelState.Clear();
        Input = new FeedbackInput();
        return Page();
    }

    public class FeedbackInput
    {
        [Required(ErrorMessage = "Please tell us your name.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Name cannot be blank.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide an email so we can follow up.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a message.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Message cannot be blank.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Message must be between 5 and 500 characters.")]
        [DataType(DataType.MultilineText)]
        public string Message { get; set; } = string.Empty;
    }
}
