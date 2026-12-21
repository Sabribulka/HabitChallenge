namespace HabitChallenge.Application.Auth;

public record AuthJwtToken(string AccessToken, DateTime ExpiresAt);