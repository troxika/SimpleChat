using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SimpleChat.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    
    public string CurrentUsername { get; set; } = "";
    
    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }
    
    public IActionResult OnGet()
    {
        // Можно установить имя пользователя из cookies или параметров
        if (Request.Cookies.ContainsKey("ChatUsername"))
        {
            CurrentUsername = Request.Cookies["ChatUsername"];
        }
        
        return Page();
    }
    
    public IActionResult OnPostSetUsername(string username)
    {
        if (!string.IsNullOrWhiteSpace(username))
        {
            CurrentUsername = username;
            
            // Сохраняем в cookie
            Response.Cookies.Append("ChatUsername", username, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = true
            });
        }
        
        return RedirectToPage();
    }
}