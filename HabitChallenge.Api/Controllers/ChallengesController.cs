using HabitChallenge.Api.Contracts;
using HabitChallenge.Application.Challenges;
using HabitChallenge.Application.Challenges.Commands.CreateChallenge;
using HabitChallenge.Application.Challenges.Commands.DeleteChallenge;
using HabitChallenge.Application.Challenges.Commands.UpdateChallenge;
using HabitChallenge.Application.Challenges.Queries.GetChallengeById;
using HabitChallenge.Application.Challenges.Queries.GetChallenges;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HabitChallenge.Api.Controllers;

[ApiController]
[Route("api/challenges")]
public class ChallengesController(ISender sender) : ControllerBase
{
        [HttpPost]
       public async Task<ActionResult<Guid>> Post(CreateChallengeCommand request, CancellationToken ct)
        {
            var result = await sender.Send(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = result}, result);
        }
        
        
        [HttpGet]
        public async Task<ActionResult<List<ChallengeDto>>> Get(CancellationToken ct)
        {
            var list = await sender.Send(new GetChallengesQuery(), ct);
            
            return Ok(list);
        }
        
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ChallengeDto>> GetById(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new GetChallengeByIdQuery(id), ct);
            
            return result == null ? NotFound() : Ok(result);
            
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Put(Guid id, UpdateChallengeRequest request, CancellationToken ct)
        {
            var result = await sender.Send(new UpdateChallengeCommand(id, request.Title, request.Description, request.DurationDays, request.PointsReward), ct);

            return result ? NoContent() : NotFound();
        }
        
        
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new DeleteChallengeCommand(id), ct);

            return result ? NoContent() : NotFound();
        }
}