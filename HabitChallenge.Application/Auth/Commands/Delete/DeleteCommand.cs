using LanguageExt;
using LanguageExt.Common;
using MediatR;
using Unit = LanguageExt.Unit;

namespace HabitChallenge.Application.Auth.Commands.Delete;

public record DeleteCommand(Guid Id) : IRequest<Either<Error, Unit>>;
