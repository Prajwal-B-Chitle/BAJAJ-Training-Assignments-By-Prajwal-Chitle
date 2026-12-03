using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bajaj.Corporate.Events.Application.Service;

public class TokenGeneratorService : ITokenGenerator
{
    private readonly SymmetricSecurityKey _key;

    public TokenGeneratorService(IConfiguration _config)
    {
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["BajajJwt:Secret"]));
    }

    public string GenerateToken(User user)
    {
        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Email,user.UserName),
            new Claim(ClaimTypes.Role,user.Role.RoleName)
        };

        var credentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.Now.AddMinutes(60),
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}