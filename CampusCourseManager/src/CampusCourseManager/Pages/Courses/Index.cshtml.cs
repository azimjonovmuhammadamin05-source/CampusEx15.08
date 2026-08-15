using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusCourseManager.Pages.Courses;

public class IndexModel : PageModel
{
    private const int PageSize = 5;

    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public PaginatedList<Course> Courses { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    [TempData]
    public string? Message { get; set; }

    public string TitleSort => string.IsNullOrEmpty(SortOrder) || SortOrder == "title_desc" ? "title_asc" : "title_desc";
    public string CreditsSort => SortOrder == "credits_asc" ? "credits_desc" : "credits_asc";
    public string InstructorSort => SortOrder == "instructor_asc" ? "instructor_desc" : "instructor_asc";

    public async Task OnGetAsync()
    {
        var query = _context.Courses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(c => c.Title.Contains(SearchTerm) || c.InstructorName.Contains(SearchTerm));
        }

        query = SortOrder switch
        {
            "title_desc" => query.OrderByDescending(c => c.Title),
            "credits_asc" => query.OrderBy(c => c.Credits),
            "credits_desc" => query.OrderByDescending(c => c.Credits),
            "instructor_asc" => query.OrderBy(c => c.InstructorName),
            "instructor_desc" => query.OrderByDescending(c => c.InstructorName),
            _ => query.OrderBy(c => c.Title)
        };

        Courses = await PaginatedList<Course>.CreateAsync(query, PageIndex, PageSize);
    }
}
