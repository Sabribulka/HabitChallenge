using LanguageExt;
using LanguageExt.Common;
using MediatR;

namespace HabitChallenge.Application.Auth.Commands.Register;

public record RegisterCommand(string Email, string Password) : IRequest<Either<Error, Guid>>;

