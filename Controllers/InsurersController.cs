using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "ADMINISTRATOR")]
public class InsurersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Insurers.OrderBy(x => x.InsurerName).AsNoTracking().ToListAsync());
    public IActionResult Create() => View(new InsurerFormViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InsurerFormViewModel model) { if (!ModelState.IsValid) return View(model); db.Insurers.Add(new Insurer { InsurerName = model.InsurerName, CoveragePercentage = model.CoveragePercentage, IsActive = model.IsActive }); await db.SaveChangesAsync(); TempData["Success"] = "Insurer created."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var x = await db.Insurers.FindAsync(id); return x is null ? NotFound() : View(new InsurerFormViewModel { InsurerId = x.InsurerId, InsurerName = x.InsurerName, CoveragePercentage = x.CoveragePercentage, IsActive = x.IsActive }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InsurerFormViewModel model) { var x = await db.Insurers.FindAsync(id); if (x is null) return NotFound(); if (!ModelState.IsValid) return View(model); x.InsurerName = model.InsurerName; x.CoveragePercentage = model.CoveragePercentage; x.IsActive = model.IsActive; await db.SaveChangesAsync(); TempData["Success"] = "Insurer updated."; return RedirectToAction(nameof(Index)); }
}
