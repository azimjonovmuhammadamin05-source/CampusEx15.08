using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Models;

/// <summary>
/// Small reusable pagination helper (bonus goal: pagination on a list page).
/// Wraps a single "page" worth of items plus the metadata needed to render
/// Previous/Next controls and the current page number.
/// </summary>
public class PaginatedList<T> : List<T>
{
    public int PageIndex { get; }
    public int TotalPages { get; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        AddRange(items);
    }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        var count = await source.CountAsync();
        var totalPages = (int)Math.Ceiling(count / (double)pageSize);

        // Keep out-of-range URLs usable instead of rendering an empty page.
        if (totalPages > 0 && pageIndex > totalPages)
        {
            pageIndex = totalPages;
        }

        var items = await source
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}
