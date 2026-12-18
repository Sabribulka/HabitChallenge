using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Errors;

public record BadRequestError(string Message, Dictionary<string, string[]> Errors) : Expected(Message, Code: 400);
