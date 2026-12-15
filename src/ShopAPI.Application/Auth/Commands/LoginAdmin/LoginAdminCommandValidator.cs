using FluentValidation;

namespace ShopAPI.Application.Auth.Commands.LoginAdmin;

public class LoginAdminCommandValidator : AbstractValidator<LoginAdminCommand>
{
    public LoginAdminCommandValidator()
    {
        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Введите логин")
            .MaximumLength(100).WithMessage("Логин не может превышать 100 символов");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Введите пароль")
            .MaximumLength(200).WithMessage("Пароль слишком длинный");
    }
}
