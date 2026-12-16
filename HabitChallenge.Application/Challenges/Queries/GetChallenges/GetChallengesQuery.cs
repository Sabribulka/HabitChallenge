using HabitChallenge.Application.Common.Models;
using MediatR;

namespace HabitChallenge.Application.Challenges.Queries.GetChallenges;

public record GetChallengesQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<ChallengeDto>>;
