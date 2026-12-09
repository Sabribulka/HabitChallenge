using LanguageExt;
using LanguageExt.Common;
using MediatR;
using Unit = LanguageExt.Unit;

namespace HabitChallenge.Application.Challenges.Commands.UpdateChallenge;

public record UpdateChallengeCommand(Guid Id, string Title, string Description, int DurationDays, int PointsReward) : IRequest<Either<Error, Unit>>;
