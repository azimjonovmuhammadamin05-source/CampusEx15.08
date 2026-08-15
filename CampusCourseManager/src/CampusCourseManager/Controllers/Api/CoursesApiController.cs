using CampusCourseManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Controllers.Api;

/// <summary>
/// Stretch goal: "Add a REST API alongside the UI, consumed by one page via JavaScript."
/// A small, read-only JSON endpoint. Consumed by Pages/Courses/Index.cshtml, which calls
/// GET /api/courses?search=... via fetch() to show live search-as-you-type suggestions
/// without a full page reload. Kept read-only (GET only) since all writes already go
/// through the validated Razor Pages / MVC forms elsewhere in the app.
/// </summary>
[ApiController]
[Route("api/courses")]
public class CoursesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CoursesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET /api/courses?search=web
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseSummary>>> Get([FromQuery] string? search)
    {
        var query = _context.Courses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => c.Title.Contains(search) || c.InstructorName.Contains(search));
        }

        var results = await query
            .OrderBy(c => c.Title)
            .Take(8)
            .Select(c => new CourseSummary(c.Id, c.Title, c.Credits, c.InstructorName))
            .ToListAsync();

        return Ok(results);
    }

    // GET /api/courses/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseSummary>> GetById(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course is null)
        {
            return NotFound();
        }

        return Ok(new CourseSummary(course.Id, course.Title, course.Credits, course.InstructorName));
    }

    public record CourseSummary(int Id, string Title, int Credits, string InstructorName);
}
