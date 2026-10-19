using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ShopAPI.WebAPI.Pages.Admin;

/// <summary>Стабильная точка входа: /Admin → дашборд.</summary>
public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/Admin/Home/Index");
    }
}
