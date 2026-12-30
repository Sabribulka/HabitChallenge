using HabitChallenge.Application.Auth;
using LanguageExt;
using LanguageExt.Common;

namespace HabitChallenge.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<Either<Error, Guid>> Create(string email, string password);
    Task<Either<Error, AuthUser>> Login(string email, string password);
    Task<Either<Error, Unit>> Delete(Guid id);
    Task<bool> Exists(Guid id);
}