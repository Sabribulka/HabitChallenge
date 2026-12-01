using FluentValidation;

namespace HabitChallenge.Application.Challenges.Commands.CreateChallenge;

public class CreateChallengeCommandValidator : AbstractValidator<CreateChallengeCommand>
{
    public CreateChallengeCommandValidator()
    {
        RuleFor(challenge => challenge.Title).NotEmpty().MaximumLength(200);
        RuleFor(challenge => challenge.Description).NotEmpty().MaximumLength(2000);
        RuleFor(challenge => challenge.DurationDays).GreaterThan(0).LessThanOrEqualTo(365);
        RuleFor(challenge => challenge.PointsReward).GreaterThanOrEqualTo(0);
    }
}