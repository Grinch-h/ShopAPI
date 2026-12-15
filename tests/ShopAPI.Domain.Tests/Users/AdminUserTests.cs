using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Users;
using Xunit;

namespace ShopAPI.Domain.Tests.Users;

public class AdminUserTests
{
    [Fact]
    public void Constructor_NormalizesLogin()
    {
        var user = new AdminUser("  Admin  ", "hash");

        Assert.Equal("admin", user.Login);
        Assert.Equal("hash", user.PasswordHash);
        Assert.True(user.IsActive);
        Assert.True((DateTime.UtcNow - user.CreatedAtUtc).TotalSeconds < 5);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void NormalizeLogin_Empty_Throws(string login)
    {
        var ex = Assert.Throws<DomainException>(() => AdminUser.NormalizeLogin(login));

        Assert.Equal("AdminUser.LoginEmpty", ex.ErrorCode);
    }

    [Fact]
    public void NormalizeLogin_TooLong_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => AdminUser.NormalizeLogin(new string('a', 101)));

        Assert.Equal("AdminUser.LoginTooLong", ex.ErrorCode);
    }

    [Fact]
    public void SetPasswordHash_Empty_Throws()
    {
        var user = new AdminUser("admin", "hash");

        var ex = Assert.Throws<DomainException>(() => user.SetPasswordHash(" "));

        Assert.Equal("AdminUser.PasswordHashEmpty", ex.ErrorCode);
    }

    [Fact]
    public void DeactivateAndActivate_ChangeIsActive()
    {
        var user = new AdminUser("admin", "hash");

        user.Deactivate();
        Assert.False(user.IsActive);

        user.Activate();
        Assert.True(user.IsActive);
    }
}
