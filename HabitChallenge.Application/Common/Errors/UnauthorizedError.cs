using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Errors;

public record UnauthorizedError(string Message) : Expected(Message, Code: 401);
