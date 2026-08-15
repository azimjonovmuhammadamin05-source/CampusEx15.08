using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Pages.Courses;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Course Course { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        Course = course;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (id != Course.Id)
        {
            return NotFound();
        }

        Course.Title = Course.Title?.Trim() ?? string.Empty;
        Course.InstructorName = Course.InstructorName?.Trim() ?? string.Empty;

        if (await CourseTitleExistsAsync(Course.Title, Course.Id))
        {
            ModelState.AddModelError(nameof(Course.Title), "A course with this title already exists.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Course).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Course.Title), "A course with this title already exists or no longer exists.");
            return Page();
        }

        TempData["Message"] = $"Course \"{Course.Title}\" was updated successfully.";
        return RedirectToPage("Index");
    }

    private Task<bool> CourseTitleExistsAsync(string title, int courseId) =>
        _context.Courses.AnyAsync(c => c.Title == title && c.Id != courseId);
}
