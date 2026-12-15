using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ShopAPI.Application.Auth.Commands.LoginAdmin;

namespace ShopAPI.WebAPI.Pages.Admin;

public class LoginModel : AdminPageModel
{
    private readonly IMediator _mediator;

    public LoginModel(IMediator mediator, ILogger<LoginModel> logger) : base(logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Admin/Home/Index");

        ViewData["Title"] = "Вход";
        ViewData["HideNav"] = true;

        return Page();
    }

    public Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        ViewData["Title"] = "Вход";
        ViewData["HideNav"] = true;

        return ExecuteAsync(async () =>
        {
            var user = await _mediator.Send(new LoginAdminCommand(Input.Login, Input.Password), ct);

            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                return Page();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Login),
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8),
                });

            TempData["Success"] = $"Добро пожаловать, {user.Login}!";

            if (!string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                return Redirect(ReturnUrl);

            return RedirectToPage("/Admin/Home/Index");
        });
    }

    public class InputModel
    {
        public string Login { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
