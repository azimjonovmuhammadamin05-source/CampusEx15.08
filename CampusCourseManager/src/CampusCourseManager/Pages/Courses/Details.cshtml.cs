using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Pages.Courses;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Course Course { get; set; } = new();

    public List<Enrollment> Enrollments { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        Course = course;
        Enrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Where(e => e.CourseId == id)
            .OrderBy(e => e.Student!.FullName)
            .ToListAsync();

        return Page();
    }
}
