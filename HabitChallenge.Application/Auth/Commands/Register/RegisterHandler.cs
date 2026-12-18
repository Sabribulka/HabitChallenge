using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using MediatR;

namespace HabitChallenge.Application.Auth.Commands.Register;

public class RegisterHandler(IIdentityService identityService): IRequestHandler<RegisterCommand, Either<Error, Guid>>
{
    public async Task<Either<Error, Guid>> Handle(RegisterCommand request, CancellationToken ct)
    {
        var result = await identityService.Create(request.Email, request.Password);
        
        return result;
    }
}