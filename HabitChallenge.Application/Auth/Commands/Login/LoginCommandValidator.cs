using FluentValidation;

namespace HabitChallenge.Application.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(data => data.Email).NotEmpty();
        RuleFor(data => data.Password).NotEmpty();
    }
}