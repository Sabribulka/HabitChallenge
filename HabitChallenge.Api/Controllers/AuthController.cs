using HabitChallenge.Application.Auth.Commands.Register;
using HabitChallenge.Application.Common.Errors;
using LanguageExt.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HabitChallenge.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<Guid>> Post(RegisterCommand request, CancellationToken ct)
    {
        var result = await sender.Send(request, ct);
        
        return result.Match<ActionResult>(Right: id => Created((string?)null,  id), error => ToErrorResult(error));
    }
    
    private ActionResult ToErrorResult(Error error)
    {
        switch (error)
        {
            case ConflictError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status409Conflict);
            case BadRequestError badRequest:
                foreach (var badRequestError in badRequest.Errors)
                {
                    foreach (var message in badRequestError.Value)
                    {
                        ModelState.AddModelError(badRequestError.Key, message);
                    }

                }
                return ValidationProblem(detail: error.Message);
            
            default: return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}