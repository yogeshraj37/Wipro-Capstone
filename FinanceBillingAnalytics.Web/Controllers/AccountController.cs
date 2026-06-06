using FinanceBillingAnalytics.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace FinanceBillingAnalytics.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager; private readonly SignInManager<IdentityUser> _signInManager;
    public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) { _userManager = userManager; _signInManager = signInManager; }
    [HttpGet] public IActionResult Login() => View();
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, false, true);
        if (result.Succeeded) return RedirectToAction("Index", "Dashboard");
        ModelState.AddModelError("", "Invalid login."); return View(vm);
    }
    [HttpGet] public IActionResult Register() => View();
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = new IdentityUser { UserName = vm.Email, Email = vm.Email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, vm.Password);
        if (result.Succeeded) { await _userManager.AddToRoleAsync(user, "FinanceUser"); await _signInManager.SignInAsync(user, false); return RedirectToAction("Index", "Dashboard"); }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description); return View(vm);
    }
    [HttpPost][ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await _signInManager.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    public IActionResult AccessDenied() => Content("Access denied");
}
