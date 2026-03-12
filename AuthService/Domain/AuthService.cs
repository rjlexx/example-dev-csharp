using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Domain;

public class AuthService
{
    private const string RoleAdmin = "ADMIN";
    private const string RoleSalesman = "SALESMAN";
    private const string RoleUser = "USER";
    private const string UserAdmin = "admin";
    
    private readonly IInsuranceAgents agents;
    private readonly AppSettings appSettings;

    public AuthService(IInsuranceAgents agents, IOptions<AppSettings> appSettings)
    {
        this.agents = agents;
        this.appSettings = appSettings.Value;
    }

    public AuthResult Authenticate(string login, string pwd)
    {
        if (login == null)
        {
            return null;
        }
        
        var agent = agents.FindByLogin(login);

        if (agent == null)
        {
            return null;
        }

        if (!agent.PasswordMatches(pwd))
        {
            return null;
        }

        var isAdmin = login == UserAdmin;
        var roles = isAdmin 
            ? new[] { RoleAdmin } 
            : new[] { RoleSalesman, RoleUser };
        var userType = isAdmin ? RoleAdmin : RoleSalesman;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(appSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new("sub", agent.Login),
                new Claim(ClaimTypes.Name, agent.Login),
                new Claim(ClaimTypes.Role, userType),
                new Claim("avatar", agent.Avatar),
                new Claim("userType", userType)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
            
        return new AuthResult
        (
            tokenHandler.WriteToken(token),
            agent.Login,
            roles,
            agent.Avatar,
            userType,
            tokenDescriptor.Expires!.Value
        );
    }

    public InsuranceAgent AgentFromLogin(string login)
    {
        if (login == null)
        {
            return null;
        }
        
        return agents.FindByLogin(login);
    }
}