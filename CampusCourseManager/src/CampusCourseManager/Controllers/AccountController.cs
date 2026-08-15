using System.Security.Claims;
using CampusCourseManager.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace CampusCourseManager.Controllers;

/// <summary>
/// Minimal cookie-based authentication used to restrict Create/Edit/Delete
/// actions to logged-in users (stretch goal). A single admin account is read
/// from configuration (see appsettings.json "AdminCredentials") - this is a
/// deliberately simple, dependency-free approach (no ASP.NET Core Identity /
/// no user database) appropriate for the scope of this exam project, and is
/// documented as demo-only in the README.
/// </summary>
public class AccountController : Controller
{
    private readonly IConfiguration _configuration;

    public AccountController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.Username = model.Username?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var expectedUsername =
            Environment.GetEnvironmentVariable("CCM_ADMIN_USERNAME") ??
            _configuration["AdminCredentials:Username"];
        var expectedPassword =
            Environment.GetEnvironmentVariable("CCM_ADMIN_PASSWORD") ??
            _configuration["AdminCredentials:Password"];

        if (string.IsNullOrWhiteSpace(expectedUsername) || string.IsNullOrWhiteSpace(expectedPassword))
        {
            ModelState.AddModelError(string.Empty,
                "Administrator credentials are not configured. Set CCM_ADMIN_USERNAME and CCM_ADMIN_PASSWORD.");
            return View(model);
        }

        if (string.Equals(model.Username, expectedUsername, StringComparison.Ordinal) &&
            string.Equals(model.Password, expectedPassword, StringComparison.Ordinal))
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, model.Username),
                new(ClaimTypes.Role, "Admin")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
