using AutoMapper;
using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static LanguageExt.Prelude;

namespace HabitChallenge.Application.Challenges.Queries.GetChallengeById;

public class GetChallengeByIdHandler(IAppDbContext db, IMapper mapper): IRequestHandler<GetChallengeByIdQuery, Option<ChallengeDto>>
{
    public async Task<Option<ChallengeDto>> Handle(GetChallengeByIdQuery request, CancellationToken ct)
    {
        var challenge = await db.Challenges.AsNoTracking().FirstOrDefaultAsync((item) => item.Id == request.Id, ct);

        if (challenge == null)
        {
            return None;
        }

        return mapper.Map<ChallengeDto>(challenge);
    }
}