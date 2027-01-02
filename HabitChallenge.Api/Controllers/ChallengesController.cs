using HabitChallenge.Api.Contracts;
using HabitChallenge.Application.Challenges;
using HabitChallenge.Application.Challenges.Commands.CreateChallenge;
using HabitChallenge.Application.Challenges.Commands.DeleteChallenge;
using HabitChallenge.Application.Challenges.Commands.UpdateChallenge;
using HabitChallenge.Application.Challenges.Queries.GetChallengeById;
using HabitChallenge.Application.Challenges.Queries.GetChallenges;
using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Models;
using LanguageExt.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HabitChallenge.Api.Controllers;

[ApiController]
[Route("api/challenges")]
public class ChallengesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Guid>> Post(CreateChallengeCommand request, CancellationToken ct)
    {
        var result = await sender.Send(request, ct);
        
        return result.Match<ActionResult>(id => CreatedAtAction(nameof(GetById),new {id}, id), (error) => ToErrorResult(error));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ChallengeDto>>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetChallengesQuery(page, pageSize), ct);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ChallengeDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new GetChallengeByIdQuery(id), ct);

        return result.Match<ActionResult<ChallengeDto>>(challengeDto => Ok(challengeDto), () => NotFound());
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Put(Guid id, UpdateChallengeRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new UpdateChallengeCommand(id, request.Title, request.Description, request.DurationDays, request.PointsReward), ct);

        return result.Match<IActionResult>(Right: _ => NoContent(), Left: ToErrorResult);
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteChallengeCommand(id), ct);

        return result.Match<IActionResult>(Right: _ => NoContent(), Left: ToErrorResult);
    }

    private ActionResult ToErrorResult(Error error)
    {
        switch (error)
        {
            case NotFoundError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status404NotFound);
            case ForbiddenError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status403Forbidden);
            
            case UnauthorizedError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status401Unauthorized);
            default: return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
