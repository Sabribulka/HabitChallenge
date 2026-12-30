using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Interfaces;
using HabitChallenge.Domain.Entities;
using LanguageExt;
using LanguageExt.Common;
using MediatR;

namespace HabitChallenge.Application.Challenges.Commands.CreateChallenge;

public class CreateChallengeHandler(IAppDbContext db, ICurrentUser currentUser, IIdentityService identityService): IRequestHandler<CreateChallengeCommand, Either<Error, Guid>>
{
    public async Task<Either<Error, Guid>> Handle(CreateChallengeCommand request, CancellationToken ct)
    {
        if (currentUser.Id == null || !await identityService.Exists(currentUser.Id.Value))
        {
            return new UnauthorizedError("User is not authenticated");
        }
        
        var challenge = new Challenge(request.Title, request.Description, request.DurationDays, request.PointsReward, currentUser.Id);
        
        db.Challenges.Add(challenge);
        await db.SaveChangesAsync(ct);

        return challenge.Id;
    }
}