using FluentValidation;

namespace HabitChallenge.Application.Challenges.Queries.GetChallenges;

public class GetChallengesQueryValidator: AbstractValidator<GetChallengesQuery>
{
    public GetChallengesQueryValidator()
    {
        RuleFor(query => query.Page).GreaterThan(0);
        RuleFor(query => query.PageSize).GreaterThan(0).LessThanOrEqualTo(100);
    }
}