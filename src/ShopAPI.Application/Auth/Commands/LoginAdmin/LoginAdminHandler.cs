using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Users;

namespace ShopAPI.Application.Auth.Commands.LoginAdmin;

public class LoginAdminHandler : IRequestHandler<LoginAdminCommand, AdminUserDto?>
{
    private readonly IAdminUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public LoginAdminHandler(IAdminUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
    }

    public async Task<AdminUserDto?> Handle(LoginAdminCommand request, CancellationToken ct)
    {
        var login = AdminUser.NormalizeLogin(request.Login);
        var user = await _users.GetByLoginAsync(login, ct);

        if (user is null || !user.IsActive)
            return null;

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            return null;

        return new AdminUserDto(user.Id, user.Login);
    }
}
