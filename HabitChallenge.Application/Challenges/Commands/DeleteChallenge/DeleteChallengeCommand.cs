using LanguageExt;
using LanguageExt.Common;
using MediatR;
using Unit = LanguageExt.Unit;

namespace HabitChallenge.Application.Challenges.Commands.DeleteChallenge;

public record DeleteChallengeCommand(Guid Id) : IRequest<Either<Error, Unit>>;
