using FinanceBillingAnalytics.Web.Services;
using FinanceBillingAnalytics.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinanceBillingAnalytics.Web.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthApiController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager; 
    private readonly JwtTokenService _jwt;
    
    public AuthApiController(UserManager<IdentityUser> userManager, JwtTokenService jwt) 
    { 
        _userManager = userManager; 
        _jwt = jwt; 
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        var user = await _userManager.FindByEmailAsync(vm.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, vm.Password)) 
            return Unauthorized("Invalid credentials");
        return Ok(new { token = await _jwt.CreateTokenAsync(user) });
    }

    [Authorize]
    [HttpGet("token")]
    public async Task<IActionResult> GetToken()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) 
            return Unauthorized("User not found or not authenticated via cookies");
        return Ok(new { token = await _jwt.CreateTokenAsync(user) });
    }
}
