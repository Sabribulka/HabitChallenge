using HabitChallenge.Application.Common.Interfaces;

namespace HabitChallenge.Api.Services;

public class CurrentUser(IHttpContextAccessor accessor): ICurrentUser
{
    public Guid? Id => Guid.TryParse(accessor.HttpContext?.User.FindFirst("sub")?.Value, out var id) ? id : null;
}