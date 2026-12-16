using AutoMapper;
using AutoMapper.QueryableExtensions;
using HabitChallenge.Application.Common.Interfaces;
using HabitChallenge.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HabitChallenge.Application.Challenges.Queries.GetChallenges;

public class GetChallengesHandler(IAppDbContext db, IMapper mapper): IRequestHandler<GetChallengesQuery, PagedResult<ChallengeDto>>
{
    public async Task<PagedResult<ChallengeDto>> Handle(GetChallengesQuery request, CancellationToken ct)
    {
        var count = await db.Challenges.CountAsync(ct);
        var items = await db.Challenges.OrderByDescending(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<ChallengeDto>(mapper.ConfigurationProvider)
            .ToListAsync(ct);

        return new PagedResult<ChallengeDto>(items, count, request.Page, request.PageSize);
    }
}