using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopAPI.Application;
using ShopAPI.Infrastructure;
using ShopAPI.Infrastructure.Persistence;
using ShopAPI.WebAPI.Middleware;
using ShopAPI.WebAPI.Seed;

var builder = WebApplication.CreateBuilder(args);

// Загрузка картинок идёт через форму, поэтому тело запроса ограничено 11 МБ:
// собственный лимит обработчика — 10 МБ, остальное отбивает Kestrel.
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 11 * 1024 * 1024;
});

// Ключи Data Protection (antiforgery-токены, cookie-аутентификация) храним
// в каталоге проекта: стандартный %LOCALAPPDATA%\ASP.NET\DataProtection-Keys
// может быть недоступен для записи и ронять рендер форм с CryptographicException.
var dataProtectionKeysPath = Path.Combine(builder.Environment.ContentRootPath, ".data-protection-keys");
Directory.CreateDirectory(dataProtectionKeysPath);

builder.Services.AddDataProtection()
    .SetApplicationName("ShopAPI")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin");
    options.Conventions.AllowAnonymousToPage("/Admin/Login");
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/Login";
        options.Cookie.Name = "ShopAPI.Admin.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/Admin/Endpoints")
                    || context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Сообщения привязки модели по умолчанию английские («The value '' is invalid»),
// а интерфейс админки полностью русский — переводим их в одном месте.
builder.Services.Configure<MvcOptions>(options =>
{
    var messages = options.ModelBindingMessageProvider;

    messages.SetValueIsInvalidAccessor(value => $"Недопустимое значение «{value}»");
    messages.SetValueMustNotBeNullAccessor(_ => "Поле обязательно для заполнения");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Недопустимое значение «{value}» для поля «{field}»");
    messages.SetUnknownValueIsInvalidAccessor(field => $"Недопустимое значение для поля «{field}»");
    messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» должно быть числом");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "Значение должно быть числом");
    messages.SetMissingBindRequiredValueAccessor(field => $"Не заполнено обязательное поле «{field}»");
    messages.SetMissingKeyOrValueAccessor(() => "Не указано значение");
    messages.SetMissingRequestBodyRequiredValueAccessor(() => "Требуется тело запроса");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"Недопустимое значение «{value}»");
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Недопустимое значение");
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Разовый запуск: применить миграции и заполнить демо-данные, не поднимая сервер.
// Использование: dotnet run --project src/ShopAPI.WebAPI -- --seed-demo
if (args.Contains("--seed-demo", StringComparer.OrdinalIgnoreCase))
{
    using var seedScope = app.Services.CreateScope();
    var db = seedScope.ServiceProvider.GetRequiredService<ShopDbContext>();
    await db.Database.MigrateAsync();
    await StartupSeeder.EnsureAdminUserAsync(app.Services, app.Configuration, app.Logger);
    await DemoDataSeeder.SeedAsync(app.Services, app.Logger);
    return;
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // В Development редирект на HTTPS ломает http://localhost:5000/Admin:
    // HTTPS-эндпоинта в профиле по умолчанию нет.
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

try
{
    await StartupSeeder.EnsureAdminUserAsync(app.Services, app.Configuration, app.Logger);
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Не удалось выполнить стартовый сид администратора");
}

app.Run();
