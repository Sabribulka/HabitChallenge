using FluentValidation;

namespace HabitChallenge.Application.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(data => data.Email).NotEmpty().MaximumLength(256).EmailAddress();
        RuleFor(data => data.Password).NotEmpty();
    }
}