using HabitChallenge.Application.Auth;

namespace HabitChallenge.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    AuthJwtToken GenerateToken(Guid id, string email);
}