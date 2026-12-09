using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Errors;

public record NotFoundError(string Message) : Expected(Message, Code: 404);