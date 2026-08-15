using CampusCourseManager.Data;
using CampusCourseManager.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusCourseManager.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /  or  /Home/Index
    // Demonstrates all three ways of passing data from a controller to a view:
    //   1) ViewBag   -> a dynamic, ad-hoc property
    //   2) ViewData  -> a dictionary lookup
    //   3) Model     -> the strongly-typed DashboardViewModel
    public async Task<IActionResult> Index()
    {
        var totalStudents = await _context.Students.CountAsync();
        var totalCourses = await _context.Courses.CountAsync();
        var totalEnrollments = await _context.Enrollments.CountAsync();

        var recentEnrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .OrderByDescending(e => e.EnrolledOn)
            .Take(5)
            .ToListAsync();

        // 1) ViewBag example
        ViewBag.WelcomeMessage = "Here is a live snapshot of the training center.";

        // 2) ViewData example
        ViewData["GeneratedAt"] = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm");

        // 3) Strongly-typed model
        var model = new DashboardViewModel
        {
            TotalStudents = totalStudents,
            TotalCourses = totalCourses,
            TotalEnrollments = totalEnrollments,
            RecentEnrollments = recentEnrollments
        };

        return View(model);
    }

    // GET: /Home/About
    // Second controller-rendered view, as required by Day 4 ("at least 2 Views").
    public IActionResult About()
    {
        ViewData["Title"] = "About";
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}
