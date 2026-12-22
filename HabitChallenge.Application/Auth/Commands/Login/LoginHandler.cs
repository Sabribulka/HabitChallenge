using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using MediatR;

namespace HabitChallenge.Application.Auth.Commands.Login;

public class LoginHandler(IIdentityService identityService, IJwtTokenGenerator jwtTokenGenerator): IRequestHandler<LoginCommand, Either<Error, AuthJwtToken>>
{
    public async Task<Either<Error, AuthJwtToken>> Handle(LoginCommand request, CancellationToken ct)
    {
        var result = await identityService.Login(request.Email, request.Password);
        
        var token = result.Map(user => jwtTokenGenerator.GenerateToken(user.Id, user.Email));

        return token;
    }
}