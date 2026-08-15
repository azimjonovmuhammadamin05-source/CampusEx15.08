using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusCourseManager.Pages.Students;

public class IndexModel : PageModel
{
    private const int PageSize = 5;

    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public PaginatedList<Student> Students { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    [TempData]
    public string? Message { get; set; }

    public string NameSort => string.IsNullOrEmpty(SortOrder) || SortOrder == "name_desc" ? "name_asc" : "name_desc";
    public string EmailSort => SortOrder == "email_asc" ? "email_desc" : "email_asc";
    public string DateSort => SortOrder == "date_asc" ? "date_desc" : "date_asc";

    public async Task OnGetAsync()
    {
        var query = _context.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(s => s.FullName.Contains(SearchTerm) || s.Email.Contains(SearchTerm));
        }

        query = SortOrder switch
        {
            "name_desc" => query.OrderByDescending(s => s.FullName),
            "email_asc" => query.OrderBy(s => s.Email),
            "email_desc" => query.OrderByDescending(s => s.Email),
            "date_asc" => query.OrderBy(s => s.EnrollmentDate),
            "date_desc" => query.OrderByDescending(s => s.EnrollmentDate),
            _ => query.OrderBy(s => s.FullName)
        };

        Students = await PaginatedList<Student>.CreateAsync(query, PageIndex, PageSize);
    }
}
