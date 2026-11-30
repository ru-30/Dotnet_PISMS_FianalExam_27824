using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.Services;

namespace PISMS_Project.Controllers;

[Authorize]
public class CustomersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search) => View(await db.Customers.Where(x => string.IsNullOrWhiteSpace(search) || x.FullName.Contains(search) || x.Phone.Contains(search)).OrderBy(x => x.FullName).AsNoTracking().ToListAsync());
    public IActionResult Create() => View(new Customer());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Customer model) { if (!PhoneNumberValidator.IsValidRwandaPhone(model.Phone)) ModelState.AddModelError(nameof(model.Phone), "Enter a valid Rwanda phone number, for example +250788123456."); if (!ModelState.IsValid) return View(model); model.Phone = model.Phone.Trim(); db.Customers.Add(model); await db.SaveChangesAsync(); TempData["Success"] = "Customer registered."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Details(int id) { var item = await db.Customers.Include(x => x.Sales).ThenInclude(x => x.Items).ThenInclude(x => x.Medicine).FirstOrDefaultAsync(x => x.CustomerId == id); return item is null ? NotFound() : View(item); }
    public async Task<IActionResult> Edit(int id) { var item = await db.Customers.FindAsync(id); return item is null ? NotFound() : View(item); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, Customer model) { if (id != model.CustomerId) return BadRequest(); if (!PhoneNumberValidator.IsValidRwandaPhone(model.Phone)) ModelState.AddModelError(nameof(model.Phone), "Enter a valid Rwanda phone number, for example +250788123456."); if (!ModelState.IsValid) return View(model); model.Phone = model.Phone.Trim(); db.Update(model); await db.SaveChangesAsync(); TempData["Success"] = "Customer updated."; return RedirectToAction(nameof(Index)); }
}
