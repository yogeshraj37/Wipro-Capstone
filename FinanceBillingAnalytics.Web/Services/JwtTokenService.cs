using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
namespace FinanceBillingAnalytics.Web.Services;

public class JwtTokenService
{
    private readonly IConfiguration _config;
    private readonly UserManager<IdentityUser> _userManager;
    public JwtTokenService(IConfiguration config, UserManager<IdentityUser> userManager) { _config = config; _userManager = userManager; }
    public async Task<string> CreateTokenAsync(IdentityUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, user.Email ?? ""), new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Email, user.Email ?? "") };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiryMinutes"]!)), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
