using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Unit = LanguageExt.Unit;
using static LanguageExt.Prelude;

namespace HabitChallenge.Application.Challenges.Commands.UpdateChallenge;

public class UpdateChallengeHandler(IAppDbContext db, ICurrentUser currentUser) : IRequestHandler<UpdateChallengeCommand, Either<Error, Unit>>
{
    public async Task<Either<Error, Unit>> Handle(UpdateChallengeCommand request, CancellationToken ct)
    {
        var challenge = await db.Challenges.FirstOrDefaultAsync((item) => item.Id == request.Id, ct);
        
        if (challenge == null)
        {
            return new NotFoundError($"Challenge {request.Id} not found");
        }

        if (challenge.CreatedById != currentUser.Id)
        {
            return new ForbiddenError("You can't edit this challenge");
        }

        challenge.Update(request.Title, request.Description, request.DurationDays, request.PointsReward);
        
        await db.SaveChangesAsync(ct);

        return unit;
    }
}