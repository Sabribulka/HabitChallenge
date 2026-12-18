using LanguageExt;
using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<Either<Error, Guid>> Create(string email, string password);
}