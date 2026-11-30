using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "ADMINISTRATOR")]
public class UsersController(ApplicationDbContext db) : Controller
{
    private static readonly string[] AllowedRoles = ["CASHIER", "PHARMACIST", "ADMINISTRATOR"];

    public async Task<IActionResult> Index() => View(await db.Users.OrderBy(x => x.Username).AsNoTracking().ToListAsync());
    public IActionResult Create() => View(new UserFormViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password)) ModelState.AddModelError(nameof(model.Password), "A password is required for a new user.");
        model.Role = model.Role.Trim().ToUpperInvariant();
        if (!AllowedRoles.Contains(model.Role)) ModelState.AddModelError(nameof(model.Role), "Select a valid user role.");
        if (!ModelState.IsValid) return View(model);
        if (await db.Users.AnyAsync(x => x.Username == model.Username)) { ModelState.AddModelError(nameof(model.Username), "Username already exists."); return View(model); }
        AccountController.CreatePasswordHash(model.Password!, out var hash, out var salt);
        db.Users.Add(new ApplicationUser { Username = model.Username.Trim(), FullName = model.FullName.Trim(), PasswordHash = hash, PasswordSalt = salt, Role = model.Role, IsActive = model.IsActive, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(); TempData["Success"] = "User created."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id) { var user = await db.Users.FindAsync(id); return user is null ? NotFound() : View(new UserFormViewModel { Id = id.ToString(), Username = user.Username, FullName = user.FullName, Role = user.Role.ToUpperInvariant(), IsActive = user.IsActive }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        var user = await db.Users.FindAsync(id); if (user is null) return NotFound();
        model.Role = model.Role.Trim().ToUpperInvariant();
        if (!AllowedRoles.Contains(model.Role)) ModelState.AddModelError(nameof(model.Role), "Select a valid user role.");
        var removingLastAdministrator = user.IsActive && user.Role.Equals("ADMINISTRATOR", StringComparison.OrdinalIgnoreCase) && (!model.IsActive || !model.Role.Equals("ADMINISTRATOR", StringComparison.OrdinalIgnoreCase));
        if (removingLastAdministrator && await db.Users.CountAsync(x => x.IsActive && x.Role == "ADMINISTRATOR") <= 1) ModelState.AddModelError(string.Empty, "The last active administrator cannot be deactivated or reassigned.");
        if (!ModelState.IsValid) return View(model);
        user.Username = model.Username.Trim(); user.FullName = model.FullName.Trim(); user.Role = model.Role; user.IsActive = model.IsActive; await db.SaveChangesAsync(); TempData["Success"] = "User updated."; return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var current) && id == current) { TempData["Error"] = "You cannot delete your own account."; return RedirectToAction(nameof(Index)); }
        var user = await db.Users.FindAsync(id); if (user is null) return NotFound();
        if (user.IsActive && user.Role.Equals("ADMINISTRATOR", StringComparison.OrdinalIgnoreCase) && await db.Users.CountAsync(x => x.IsActive && x.Role == "ADMINISTRATOR") <= 1) { TempData["Error"] = "The last active administrator cannot be deleted."; return RedirectToAction(nameof(Index)); }
        db.Users.Remove(user); await db.SaveChangesAsync(); TempData["Success"] = "User deleted."; return RedirectToAction(nameof(Index));
    }
}
