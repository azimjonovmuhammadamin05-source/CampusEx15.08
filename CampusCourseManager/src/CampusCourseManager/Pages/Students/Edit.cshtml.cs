using CampusCourseManager.Data;
using CampusCourseManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Pages.Students;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Student Student { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        Student = student;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (id != Student.Id)
        {
            return NotFound();
        }

        Student.FullName = Student.FullName?.Trim() ?? string.Empty;
        Student.Email = Student.Email?.Trim() ?? string.Empty;

        if (await StudentEmailExistsAsync(Student.Email, Student.Id))
        {
            ModelState.AddModelError(nameof(Student.Email), "A student with this email address already exists.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Student).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
        {
            if (!await StudentExistsAsync(Student.Id))
            {
                return NotFound();
            }
            throw;
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Student.Email), "This email address is already in use.");
            return Page();
        }

        TempData["Message"] = $"Student \"{Student.FullName}\" was updated successfully.";
        return RedirectToPage("Index");
    }

    private async Task<bool> StudentExistsAsync(int id) =>
        await _context.Students.FindAsync(id) is not null;

    private Task<bool> StudentEmailExistsAsync(string email, int studentId) =>
        _context.Students.AnyAsync(s => s.Email == email && s.Id != studentId);
}
