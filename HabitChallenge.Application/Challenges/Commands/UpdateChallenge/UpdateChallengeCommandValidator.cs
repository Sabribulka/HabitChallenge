using FluentValidation;

namespace HabitChallenge.Application.Challenges.Commands.UpdateChallenge;

public class UpdateChallengeCommandValidator : AbstractValidator<UpdateChallengeCommand>
{
    public UpdateChallengeCommandValidator()
    {
        RuleFor(challenge => challenge.Title).NotEmpty().MaximumLength(200);
        RuleFor(challenge => challenge.Description).NotEmpty().MaximumLength(2000);
        RuleFor(challenge => challenge.DurationDays).GreaterThan(0).LessThanOrEqualTo(365);
        RuleFor(challenge => challenge.PointsReward).GreaterThanOrEqualTo(0);
        RuleFor(challenge => challenge.Id).NotEmpty();
    }
}