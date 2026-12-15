using Microsoft.EntityFrameworkCore;
using ShopAPI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace ShopAPI.Integration.Tests.Persistence;

// Общая PostgreSQL-база для интеграционных тестов. По умолчанию поднимается
// контейнер Testcontainers. В окружениях, где Docker недоступен, можно задать
// SHOPAPI_TEST_CONNECTION — строку подключения к отдельной тестовой базе
// (она будет пересоздана).
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer? _container;
    private readonly string _externalConnectionString;

    public PostgresFixture()
    {
        _externalConnectionString = Environment.GetEnvironmentVariable("SHOPAPI_TEST_CONNECTION") ?? string.Empty;

        if (string.IsNullOrWhiteSpace(_externalConnectionString))
        {
            _container = new PostgreSqlBuilder("postgres:16")
                .WithDatabase("shopapi_tests")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();
        }
    }

    public string ConnectionString => _container is null
        ? _externalConnectionString
        : _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        if (_container is not null)
            await _container.StartAsync();

        await using var context = CreateContext();

        if (_container is null)
            await context.Database.EnsureDeletedAsync();

        await context.Database.MigrateAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
            await _container.DisposeAsync();
    }

    public ShopDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        return new ShopDbContext(options);
    }
}
