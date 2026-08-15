using CampusCourseManager.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ---------------------------------------------------------

// Both Razor Pages (Students, Courses, Welcome, Feedback) and
// MVC Controllers + Views (Home dashboard, Enrollments, Account, and the
// read-only Courses REST API) live in the same project and share the same
// database.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie authentication (stretch goal): a minimal login restricts
// Create/Edit/Delete actions across both the Razor Pages and MVC modules.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });
builder.Services.AddAuthorization();

// Antiforgery tokens are normally only read from form fields. Enabling a
// header name lets the AJAX delete on the Enrollments list (fetch()) send
// the token as a request header instead of a form post.
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

var app = builder.Build();

// ---- Database creation + seed data ------------------------------------

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    DbInitializer.Seed(db);
}

// ---- Middleware pipeline ------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// MVC route (Dashboard, Enrollments, Account, and the Courses REST API
// controller, which is attribute-routed at /api/courses).
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Razor Pages route (Welcome, Feedback, Students, Courses)
app.MapRazorPages();

app.Run();
