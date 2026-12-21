using System.Text;
using HabitChallenge.Application.Auth;
using HabitChallenge.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HabitChallenge.Infrastructure.Identity;

public class JwtTokenGenerator(IOptions<JwtOptions> options): IJwtTokenGenerator
{
    public AuthJwtToken GenerateToken(Guid id, string email)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Key));

        var expires = DateTime.UtcNow.AddMinutes(options.Value.ExpiresInMinutes);
        
        var descriptor = new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = id, 
                [JwtRegisteredClaimNames.Email] = email,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            },
            Expires = expires,
            SigningCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256),
            Issuer = options.Value.Issuer,
            Audience = options.Value.Audience
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new AuthJwtToken(token, expires);
    }
}