using ShopAPI.Infrastructure.Services;
using Xunit;

namespace ShopAPI.Integration.Tests.Services;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_IsNotPlainText_AndVerifies()
    {
        var hash = _hasher.Hash("Admin123!");

        Assert.NotEqual("Admin123!", hash);
        Assert.StartsWith("PBKDF2$", hash);
        Assert.True(_hasher.Verify("Admin123!", hash));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        Assert.NotEqual(_hasher.Hash("same"), _hasher.Hash("same"));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hash = _hasher.Hash("Admin123!");

        Assert.False(_hasher.Verify("wrong", hash));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-hash")]
    [InlineData("PBKDF2$abc$bad$bad")]
    public void Verify_MalformedHash_ReturnsFalse(string hash)
    {
        Assert.False(_hasher.Verify("Admin123!", hash));
    }
}
