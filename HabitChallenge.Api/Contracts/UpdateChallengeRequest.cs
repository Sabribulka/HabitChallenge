namespace HabitChallenge.Api.Contracts;

public record UpdateChallengeRequest(string Title, string Description, int DurationDays, int PointsReward);
