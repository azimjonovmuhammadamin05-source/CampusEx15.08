using CampusCourseManager.Data;
using CampusCourseManager.Models;
using CampusCourseManager.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Controllers;

public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public EnrollmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Enrollments  (public - anyone can view the list)
    public async Task<IActionResult> Index()
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .OrderByDescending(e => e.EnrolledOn)
            .ToListAsync();

        return View(enrollments);
    }

    // GET: /Enrollments/Details/5  (public)
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var enrollment = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment is null) return NotFound();

        return View(enrollment);
    }

    // GET: /Enrollments/Create  (requires login - stretch goal)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var viewModel = new EnrollmentFormViewModel
        {
            Enrollment = new Enrollment { EnrolledOn = DateTime.Today },
            Students = await BuildStudentListAsync(),
            Courses = await BuildCourseListAsync()
        };

        return View(viewModel);
    }

    // POST: /Enrollments/Create
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EnrollmentFormViewModel viewModel)
    {
        await ValidateReferencesAsync(viewModel.Enrollment);
        await ValidateNoDuplicateEnrollmentAsync(viewModel.Enrollment, excludingId: null);

        if (!ModelState.IsValid)
        {
            viewModel.Students = await BuildStudentListAsync(viewModel.Enrollment.StudentId);
            viewModel.Courses = await BuildCourseListAsync(viewModel.Enrollment.CourseId);
            return View(viewModel);
        }

        _context.Enrollments.Add(viewModel.Enrollment);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty,
                "The enrollment could not be saved. The student/course may no longer exist or the enrollment may already exist.");
            viewModel.Students = await BuildStudentListAsync(viewModel.Enrollment.StudentId);
            viewModel.Courses = await BuildCourseListAsync(viewModel.Enrollment.CourseId);
            return View(viewModel);
        }

        TempData["Message"] = "Enrollment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Enrollments/Edit/5  (requires login)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();

        var viewModel = new EnrollmentFormViewModel
        {
            Enrollment = enrollment,
            Students = await BuildStudentListAsync(enrollment.StudentId),
            Courses = await BuildCourseListAsync(enrollment.CourseId)
        };

        return View(viewModel);
    }

    // POST: /Enrollments/Edit/5
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EnrollmentFormViewModel viewModel)
    {
        if (id != viewModel.Enrollment.Id) return NotFound();

        await ValidateReferencesAsync(viewModel.Enrollment);
        await ValidateNoDuplicateEnrollmentAsync(viewModel.Enrollment, excludingId: id);

        if (!ModelState.IsValid)
        {
            viewModel.Students = await BuildStudentListAsync(viewModel.Enrollment.StudentId);
            viewModel.Courses = await BuildCourseListAsync(viewModel.Enrollment.CourseId);
            return View(viewModel);
        }

        _context.Attach(viewModel.Enrollment).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty,
                "The enrollment could not be updated. The student/course may no longer exist or the enrollment may already exist.");
            viewModel.Students = await BuildStudentListAsync(viewModel.Enrollment.StudentId);
            viewModel.Courses = await BuildCourseListAsync(viewModel.Enrollment.CourseId);
            return View(viewModel);
        }

        TempData["Message"] = "Enrollment updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Enrollments/Delete/5  (requires login) - classic confirm page,
    // kept as a non-JS fallback alongside the AJAX delete used on the list.
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var enrollment = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment is null) return NotFound();

        return View(enrollment);
    }

    // POST: /Enrollments/Delete/5
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment is not null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Enrollment deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Enrollments/DeleteAjax/5
    // Stretch goal: "Add AJAX-based delete confirmation using fetch() instead
    // of full page reload." Used by the Delete button on Enrollments/Index -
    // the row is removed from the page via JavaScript once this returns 200,
    // with no full-page navigation. Requires login, same as the other
    // mutating actions, and returns 401/403 (handled client-side) if not.
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAjax(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment is null)
        {
            return NotFound();
        }

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();

        return Json(new { success = true, id });
    }

    // Custom server-side validation rule (Day 5 requirement): a student
    // cannot be enrolled in the same course twice.

    private async Task ValidateReferencesAsync(Enrollment enrollment)
    {
        if (!await _context.Students.AnyAsync(s => s.Id == enrollment.StudentId))
        {
            ModelState.AddModelError(nameof(enrollment.StudentId), "The selected student does not exist.");
        }

        if (!await _context.Courses.AnyAsync(c => c.Id == enrollment.CourseId))
        {
            ModelState.AddModelError(nameof(enrollment.CourseId), "The selected course does not exist.");
        }
    }

    private async Task ValidateNoDuplicateEnrollmentAsync(Enrollment enrollment, int? excludingId)
    {
        var duplicateExists = await _context.Enrollments.AnyAsync(e =>
            e.StudentId == enrollment.StudentId &&
            e.CourseId == enrollment.CourseId &&
            (excludingId == null || e.Id != excludingId));

        if (duplicateExists)
        {
            ModelState.AddModelError(string.Empty, "This student is already enrolled in the selected course.");
        }
    }

    private async Task<List<SelectListItem>> BuildStudentListAsync(int? selectedId = null)
    {
        var students = await _context.Students.OrderBy(s => s.FullName).ToListAsync();
        return students
            .Select(s => new SelectListItem(s.FullName, s.Id.ToString(), s.Id == selectedId))
            .ToList();
    }

    private async Task<List<SelectListItem>> BuildCourseListAsync(int? selectedId = null)
    {
        var courses = await _context.Courses.OrderBy(c => c.Title).ToListAsync();
        return courses
            .Select(c => new SelectListItem(c.Title, c.Id.ToString(), c.Id == selectedId))
            .ToList();
    }
}
