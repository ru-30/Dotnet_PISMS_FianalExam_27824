using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Services;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "PHARMACIST,ADMINISTRATOR")]
public class StockReceptionsController(ApplicationDbContext db, InventoryService inventory) : Controller
{
    public async Task<IActionResult> Index() => View(await db.StockReceptions.Include(x => x.Supplier).Include(x => x.Medicine).OrderByDescending(x => x.Date).AsNoTracking().ToListAsync());
    public async Task<IActionResult> Create() { await PopulateAsync(); return View(new ReceptionViewModel()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReceptionViewModel model) { if (!ModelState.IsValid) { await PopulateAsync(); return View(model); } var result = await inventory.ReceiveAsync(model); if (!result.Success) { ModelState.AddModelError(string.Empty, result.Error!); await PopulateAsync(); return View(model); } TempData["Success"] = "Stock received and inventory updated."; return RedirectToAction(nameof(Index)); }
    private async Task PopulateAsync() { ViewBag.Suppliers = await db.Suppliers.OrderBy(x => x.Name).ToListAsync(); ViewBag.Medicines = await db.Medicines.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(); }
}
