using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Errors;

public record ForbiddenError(string Message) : Expected(Message, Code: 403);
