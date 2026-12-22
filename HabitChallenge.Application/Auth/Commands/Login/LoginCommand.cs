using LanguageExt;
using LanguageExt.Common;
using MediatR;

namespace HabitChallenge.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<Either<Error, AuthJwtToken>>;

