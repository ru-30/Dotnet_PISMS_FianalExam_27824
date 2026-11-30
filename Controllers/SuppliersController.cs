using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.Services;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "PHARMACIST,ADMINISTRATOR")]
public class SuppliersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search) => View(await db.Suppliers.Where(x => string.IsNullOrWhiteSpace(search) || x.Name.Contains(search) || x.Phone.Contains(search)).OrderBy(x => x.Name).AsNoTracking().ToListAsync());
    public IActionResult Create() => View(new Supplier());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Supplier model) { if (!PhoneNumberValidator.IsValidRwandaPhone(model.Phone)) ModelState.AddModelError(nameof(model.Phone), "Enter a valid Rwanda phone number, for example +250788123456."); if (!ModelState.IsValid) return View(model); model.Phone = model.Phone.Trim(); db.Suppliers.Add(model); await db.SaveChangesAsync(); TempData["Success"] = "Supplier registered."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var item = await db.Suppliers.FindAsync(id); return item is null ? NotFound() : View(item); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Supplier model) { if (id != model.SupplierId) return BadRequest(); if (!PhoneNumberValidator.IsValidRwandaPhone(model.Phone)) ModelState.AddModelError(nameof(model.Phone), "Enter a valid Rwanda phone number, for example +250788123456."); if (!ModelState.IsValid) return View(model); model.Phone = model.Phone.Trim(); db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = "Supplier updated."; return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id) { var item = await db.Suppliers.Include(x => x.StockReceptions).FirstOrDefaultAsync(x => x.SupplierId == id); if (item is null) return NotFound(); if (item.StockReceptions.Count != 0) TempData["Error"] = "A supplier with reception history cannot be deleted."; else { db.Remove(item); await db.SaveChangesAsync(); TempData["Success"] = "Supplier deleted."; } return RedirectToAction(nameof(Index)); }
}
