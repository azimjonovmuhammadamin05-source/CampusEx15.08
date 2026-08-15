using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Pages.Courses;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Course Course { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Course.Title = Course.Title?.Trim() ?? string.Empty;
        Course.InstructorName = Course.InstructorName?.Trim() ?? string.Empty;

        if (await CourseTitleExistsAsync(Course.Title, null))
        {
            ModelState.AddModelError(nameof(Course.Title), "A course with this title already exists.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Courses.Add(Course);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Course.Title), "A course with this title already exists.");
            return Page();
        }

        TempData["Message"] = $"Course \"{Course.Title}\" was created successfully.";
        return RedirectToPage("Index");
    }

    private Task<bool> CourseTitleExistsAsync(string title, int? excludingId) =>
        _context.Courses.AnyAsync(c => c.Title == title && (excludingId == null || c.Id != excludingId));
}
