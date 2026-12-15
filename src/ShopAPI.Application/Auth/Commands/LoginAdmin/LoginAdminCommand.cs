using MediatR;

namespace ShopAPI.Application.Auth.Commands.LoginAdmin;

public record LoginAdminCommand(string Login, string Password) : IRequest<AdminUserDto?>;
