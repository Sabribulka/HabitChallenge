using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Errors;

public record ConflictError(string Message) : Expected(Message, Code: 409);
