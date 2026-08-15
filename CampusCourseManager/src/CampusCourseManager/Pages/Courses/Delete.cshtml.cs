using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Pages.Courses;

[Authorize(Roles = "Admin")]
public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Course Course { get; set; } = new();

    public int EnrollmentCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        Course = course;
        EnrollmentCount = await _context.Enrollments.CountAsync(e => e.CourseId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Course \"{course.Title}\" was deleted.";

        return RedirectToPage("Index");
    }
}
