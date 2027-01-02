using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using MediatR;
using Unit = LanguageExt.Unit;
using static LanguageExt.Prelude;

namespace HabitChallenge.Application.Challenges.Commands.DeleteChallenge;

public class DeleteChallengeHandler(IAppDbContext db, ICurrentUser currentUser) : IRequestHandler<DeleteChallengeCommand, Either<Error, Unit>>
{
    public async Task<Either<Error, Unit>> Handle(DeleteChallengeCommand request, CancellationToken ct)
    {
        var challenge = await db.Challenges.FindAsync([request.Id], ct);
        
        if (challenge == null)
        {
            return new NotFoundError($"Challenge {request.Id} not found");
        }

        if (challenge.CreatedById != currentUser.Id)
        {
            return new ForbiddenError("You can't remove this challenge");
        }
        
        db.Challenges.Remove(challenge);
        
        await db.SaveChangesAsync(ct);

        return unit;
    }
}