using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using ShopAPI.Application.Common.Behaviors;
using ShopAPI.Domain.Policies;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        AddDomainServices(services);

        return services;
    }

    private static void AddDomainServices(IServiceCollection services)
    {
        services.AddScoped<CategoryDomainService>();
        services.AddScoped<ProductDomainService>();
        services.AddScoped<AttributeDomainService>();

        services.AddScoped<TenantPolicy>();
        services.AddScoped<CategoryPolicy>();
        services.AddScoped<AttributePolicy>();
        services.AddScoped<AttributeValuePolicy>();

        services.AddScoped<ShopAPI.Application.Showcase.Services.ShowcaseCatalogService>();
    }
}