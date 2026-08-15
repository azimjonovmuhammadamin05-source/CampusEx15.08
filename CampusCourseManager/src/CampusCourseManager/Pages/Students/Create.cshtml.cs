using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Pages.Students;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Student Student { get; set; } = new() { EnrollmentDate = DateTime.Today };

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Student.FullName = Student.FullName?.Trim() ?? string.Empty;
        Student.Email = Student.Email?.Trim() ?? string.Empty;

        if (await StudentEmailExistsAsync(Student.Email, null))
        {
            ModelState.AddModelError(nameof(Student.Email), "A student with this email address already exists.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Students.Add(Student);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Student.Email), "This email address is already in use.");
            return Page();
        }

        TempData["Message"] = $"Student \"{Student.FullName}\" was created successfully.";
        return RedirectToPage("Index");
    }

    private Task<bool> StudentEmailExistsAsync(string email, int? excludingId) =>
        _context.Students.AnyAsync(s => s.Email == email && (excludingId == null || s.Id != excludingId));
}
