using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ShopAPI.WebAPI.Pages.Admin;

// /Admin — стабильная точка входа, просто ведёт на дашборд
public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/Admin/Home/Index");
    }
}
