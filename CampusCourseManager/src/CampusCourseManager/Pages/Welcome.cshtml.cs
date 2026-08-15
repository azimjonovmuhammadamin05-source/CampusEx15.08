using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusCourseManager.Pages;

public class WelcomeModel : PageModel
{
    public string Greeting { get; private set; } = string.Empty;
    public DateTime ServerTime { get; private set; }

    public void OnGet()
    {
        ServerTime = DateTime.Now;

        Greeting = ServerTime.Hour switch
        {
            < 12 => "Good morning",
            < 18 => "Good afternoon",
            _ => "Good evening"
        };
    }
}
