using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

public class AccountController(ApplicationDbContext db, IMemoryCache loginCache) : Controller
{
    [AllowAnonymous] public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel());

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) { ModelState.AddModelError(string.Empty, "Please enter your username and password"); return View(model); }
        var username = model.Username?.Trim();
        var cacheKey = $"login-attempt:{username?.ToUpperInvariant()}";
        var attempt = loginCache.Get<LoginAttemptState>(cacheKey) ?? new LoginAttemptState();
        if (attempt.LockedUntil is { } lockedUntil && lockedUntil > DateTimeOffset.UtcNow)
        {
            ModelState.AddModelError(string.Empty, "Too many failed attempts. Try again in one minute.");
            return View(model);
        }
        var user = await db.Users.SingleOrDefaultAsync(x => x.Username == username);
        if (user is null || !user.IsActive || !VerifyPassword(model.Password, user.PasswordHash, user.PasswordSalt))
        {
            attempt.FailedAttempts++;
            if (attempt.FailedAttempts >= 3)
            {
                attempt.LockedUntil = DateTimeOffset.UtcNow.AddMinutes(1);
                attempt.FailedAttempts = 0;
            }
            loginCache.Set(cacheKey, attempt, TimeSpan.FromMinutes(1));
            ModelState.AddModelError(string.Empty, attempt.LockedUntil is not null ? "Too many failed attempts. Try again in one minute." : "Invalid username or password.");
            return View(model);
        }
        loginCache.Remove(cacheKey);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), new Claim(ClaimTypes.Name, user.FullName), new Claim(ClaimTypes.Role, user.Role.ToUpperInvariant()) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)), new AuthenticationProperties { IsPersistent = model.RememberMe });
        TempData["Success"] = "Login successful!";
        return LocalRedirect(returnUrl ?? Url.Action("Index", "Home")!);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return RedirectToAction(nameof(Login)); }
    [Authorize] public IActionResult ChangePassword() => View(new ChangePasswordViewModel());
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); var user = await db.Users.FindAsync(id);
        if (user is null || !VerifyPassword(model.CurrentPassword, user.PasswordHash, user.PasswordSalt)) { ModelState.AddModelError(string.Empty, "Current password is incorrect."); return View(model); }
        CreatePasswordHash(model.NewPassword, out var hash, out var salt); user.PasswordHash = hash; user.PasswordSalt = salt; await db.SaveChangesAsync(); TempData["Success"] = "Password changed successfully."; return RedirectToAction("Index", "Home");
    }
    [AllowAnonymous] public IActionResult AccessDenied() => View();
    private static bool VerifyPassword(string password, byte[] hash, byte[] salt) => hash.Length > 0 && CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 100000, HashAlgorithmName.SHA256, 64), hash);
    public static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt) { salt = RandomNumberGenerator.GetBytes(32); hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 100000, HashAlgorithmName.SHA256, 64); }
}
