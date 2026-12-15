using ShopAPI.Application.Auth.Commands.LoginAdmin;
using ShopAPI.Application.Tests.Fakes;
using ShopAPI.Domain.Users;
using Xunit;

namespace ShopAPI.Application.Tests.Auth;

public class LoginAdminHandlerTests
{
    private static (LoginAdminHandler Handler, FakeAdminUserRepository Users) CreateHandler()
    {
        var users = new FakeAdminUserRepository();
        return (new LoginAdminHandler(users, new FakePasswordHasher()), users);
    }

    [Fact]
    public async Task ValidCredentials_ReturnUser()
    {
        var (handler, users) = CreateHandler();
        users.Add(new AdminUser("admin", new FakePasswordHasher().Hash("Admin123!")));

        var result = await handler.Handle(new LoginAdminCommand("  ADMIN  ", "Admin123!"), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("admin", result!.Login);
    }

    [Fact]
    public async Task WrongPassword_ReturnsNull()
    {
        var (handler, users) = CreateHandler();
        users.Add(new AdminUser("admin", new FakePasswordHasher().Hash("Admin123!")));

        var result = await handler.Handle(new LoginAdminCommand("admin", "wrong"), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task InactiveUser_ReturnsNull()
    {
        var (handler, users) = CreateHandler();
        var user = new AdminUser("admin", new FakePasswordHasher().Hash("Admin123!"));
        user.Deactivate();
        users.Add(user);

        var result = await handler.Handle(new LoginAdminCommand("admin", "Admin123!"), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task UnknownLogin_ReturnsNull()
    {
        var (handler, _) = CreateHandler();

        var result = await handler.Handle(new LoginAdminCommand("nobody", "Admin123!"), CancellationToken.None);

        Assert.Null(result);
    }
}
