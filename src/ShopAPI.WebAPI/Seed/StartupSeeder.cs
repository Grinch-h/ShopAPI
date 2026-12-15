using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Users;

namespace ShopAPI.WebAPI.Seed;

public static class StartupSeeder
{
    // Создаёт стартового администратора, если в admin_users ещё пусто.
    // Логин и пароль берутся из конфигурации Auth:SeedAdmin.
    public static async Task EnsureAdminUserAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken ct = default)
    {
        using var scope = services.CreateScope();

        var users = scope.ServiceProvider.GetRequiredService<IAdminUserRepository>();

        if (await users.AnyAsync(ct))
            return;

        var login = configuration["Auth:SeedAdmin:Login"];
        var password = configuration["Auth:SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Стартовый администратор не создан: не заданы Auth:SeedAdmin:Login/Password");
            return;
        }

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        await users.AddAsync(new AdminUser(login, hasher.Hash(password)), ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Создан стартовый администратор {Login}", AdminUser.NormalizeLogin(login));
    }
}
