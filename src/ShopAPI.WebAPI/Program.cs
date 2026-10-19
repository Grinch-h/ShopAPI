using ShopAPI.Application;
using ShopAPI.Infrastructure;
using ShopAPI.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Загрузка картинок идёт через форму, поэтому тело запроса ограничено 11 МБ:
// собственный лимит обработчика — 10 МБ, остальное отбивает Kestrel.
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 11 * 1024 * 1024;
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddRazorPages();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // В Development редирект на HTTPS ломает http://localhost:5168/Admin:
    // HTTPS-эндпоинта в профиле по умолчанию нет.
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.MapControllers();
app.MapRazorPages();

app.Run();