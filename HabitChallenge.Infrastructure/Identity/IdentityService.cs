using HabitChallenge.Application.Auth;
using HabitChallenge.Application.Common.Errors;
using HabitChallenge.Application.Common.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using Microsoft.AspNetCore.Identity;
using static LanguageExt.Prelude;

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

    public async Task<Either<Error, AuthUser>> Login(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            return new UnauthorizedError("Email or password is incorrect");
        }
        
        return new AuthUser(user.Id, user.Email!);
    }
    
    public async Task<Either<Error, Unit>> Delete(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());

        if (user == null)
        {
            return new NotFoundError("There is no user");
        }
        
        var result = await userManager.DeleteAsync(user);
        
        if (result.Succeeded)
        {
            return unit;
        }

        return new ConflictError("A user already deleted");
    }

    public async Task<bool> Exists(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());

        return user != null;
    }
}