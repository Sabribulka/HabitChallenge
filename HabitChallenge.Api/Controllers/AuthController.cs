using System.Security.Claims;
using HabitChallenge.Application.Auth;
using HabitChallenge.Application.Auth.Commands.Delete;
using HabitChallenge.Application.Auth.Commands.Login;
using HabitChallenge.Application.Auth.Commands.Register;
using HabitChallenge.Application.Common.Errors;
using LanguageExt.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
    
    [HttpPost("login")]
    public async Task<ActionResult<AuthJwtToken>> Post(LoginCommand request, CancellationToken ct)
    {
        var result = await sender.Send(request, ct);
        
        return result.Match<ActionResult>(Right: token => Ok(token), error => ToErrorResult(error));
    }
    
    [HttpDelete("me")]
    [Authorize]
    public async Task<ActionResult> Delete(CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue("sub"), out var gid))
        {
            return Unauthorized();
        }
        
        var result = await sender.Send(new DeleteCommand(gid), ct);
        
        return result.Match<ActionResult>(Right: _ => NoContent(), error => ToErrorResult(error));
    }
    
    private ActionResult ToErrorResult(Error error)
    {
        switch (error)
        {
            case ConflictError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status409Conflict);
            case UnauthorizedError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status401Unauthorized);
            case NotFoundError:
                return Problem(detail: error.Message, statusCode: StatusCodes.Status404NotFound);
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