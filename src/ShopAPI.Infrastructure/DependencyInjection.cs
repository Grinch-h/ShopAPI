using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Infrastructure.Options;
using ShopAPI.Infrastructure.Persistence;
using ShopAPI.Infrastructure.Repositories;
using ShopAPI.Infrastructure.Services;

namespace ShopAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddPersistence(configuration);
        services.AddRepositories();
        services.AddDomainServices();
        services.AddImageServices();
        services.AddAuthServices();
        services.AddOptions(configuration);

        return services;
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Строка подключения 'Default' не найдена в конфигурации.");

        services.AddDbContext<ShopDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryAttributeRepository, CategoryAttributeRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IAdminUserRepository, AdminUserRepository>();
        services.AddScoped<IProductAttributeFilterRepository, ProductAttributeFilterRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    private static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<ITenantService, ConfigTenantService>();

        return services;
    }

    private static IServiceCollection AddImageServices(this IServiceCollection services)
    {
        services.AddScoped<IImageStorage, S3ImageStorage>();
        services.AddScoped<IImageUrlBuilder, CdnImageUrlBuilder>();

        return services;
    }

    private static IServiceCollection AddAuthServices(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        return services;
    }

    private static IServiceCollection AddOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TenantOptions>(
            configuration.GetSection(TenantOptions.SectionName));

        services.Configure<S3Options>(
            configuration.GetSection(S3Options.SectionName));

        services.Configure<CdnOptions>(
            configuration.GetSection(CdnOptions.SectionName));

        return services;
    }
}