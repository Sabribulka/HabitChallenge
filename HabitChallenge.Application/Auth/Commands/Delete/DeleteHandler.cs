using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using MediatR;
using Unit = LanguageExt.Unit;

namespace HabitChallenge.Application.Auth.Commands.Delete;

public class DeleteHandler(IIdentityService identityService, ICurrentUser currentUser) : IRequestHandler<DeleteCommand, Either<Error, Unit>>
{
    public async Task<Either<Error, Unit>> Handle(DeleteCommand request, CancellationToken ct)
    {
        if (currentUser.Id == null)
        {
            return new UnauthorizedError("User is not authenticated");
        }
        
        return await identityService.Delete(currentUser.Id.Value);
    }
}