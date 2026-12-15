using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Users;

public class AdminUser
{
    public int Id { get; private set; }
    public string Login { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private AdminUser() { }

    public AdminUser(string login, string passwordHash, bool isActive = true)
    {
        Login = NormalizeLogin(login);
        SetPasswordHash(passwordHash);
        IsActive = isActive;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static string NormalizeLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new DomainException("Логин не может быть пустым", "AdminUser.LoginEmpty");

        var normalized = login.Trim().ToLowerInvariant();

        if (normalized.Length > 100)
            throw new DomainException("Логин не может превышать 100 символов", "AdminUser.LoginTooLong");

        return normalized;
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Хэш пароля не может быть пустым", "AdminUser.PasswordHashEmpty");

        if (passwordHash.Length > 500)
            throw new DomainException("Хэш пароля слишком длинный", "AdminUser.PasswordHashTooLong");

        PasswordHash = passwordHash;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
