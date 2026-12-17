using System.Security.Claims;
using FSD_Assignment2.Repositories;
using FSD_Assignment2.ViewModels;
using FSD_Assignment2.Domain;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FSD_Assignment2.Controllers;

[Route("account")]
public class AccountController(IUserRepository users, IPasswordHasher<AppUser> hasher) : Controller
{
    [HttpGet("sign-in")]
    public IActionResult SignIn() => View(new LoginViewModel());

    [HttpPost("sign-in")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("sign-in")]
    public async Task<IActionResult> SignIn(LoginViewModel model, CancellationToken cancellationToken)
    {
        var normalizedEmail = model.Email?.Trim().ToLowerInvariant();
        if (ModelState.IsValid && normalizedEmail != null)
        {
            var user = await users.GetUserByEmailAsync(normalizedEmail, cancellationToken);
            if (user is not null && hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) != PasswordVerificationResult.Failed)
            {
                var identity = new ClaimsIdentity(
                    [new Claim(ClaimTypes.NameIdentifier, user.Id), new Claim(ClaimTypes.Name, user.Email)],
                    CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "Home");
            }
        }

        if (ModelState.IsValid)
            ModelState.AddModelError("", "The email or password is incorrect.");
        return View(model);
    }

    [Authorize]
    [HttpPost("sign-out")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignOutAccount()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("SignIn");
    }
}
