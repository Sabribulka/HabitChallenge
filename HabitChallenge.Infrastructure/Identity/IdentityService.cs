using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using Microsoft.AspNetCore.Identity;

namespace HabitChallenge.Infrastructure.Identity;

public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{
    public async Task<Either<Error, Guid>> Create(string email, string password)
    {
        var user = new ApplicationUser { UserName = email, Email = email }; 
        var result = await userManager.CreateAsync(user, password);
        
        if (result.Succeeded)
        {
            return user.Id;
        }

        var isDuplicateEmailError =
            result.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName");

        var errors = result.Errors
            .GroupBy(e => e.Code)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.Description).ToArray());

        return isDuplicateEmailError
            ? new ConflictError($"A user with email {user.Email} already exists")
            : new BadRequestError("Registration failed", errors);
    }
}