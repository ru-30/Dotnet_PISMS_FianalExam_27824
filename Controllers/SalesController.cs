using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.Services;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "CASHIER,PHARMACIST,ADMINISTRATOR")]
public class SalesController(ApplicationDbContext db, SalesService salesService) : Controller
{
    public async Task<IActionResult> Index() { await PopulateAsync(); return View(new SaleViewModel()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(SaleViewModel model)
    {
        if (!ModelState.IsValid) { await PopulateAsync(); return View("Index", model); }
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Challenge();
        var result = await salesService.ConfirmAsync(model, userId);
        if (!result.Success) { ModelState.AddModelError(string.Empty, result.Error!); await PopulateAsync(); return View("Index", model); }
        TempData["Success"] = $"Sale confirmed. Receipt {result.Sale!.ReceiptNumber}";
        return RedirectToAction(nameof(Receipt), new { id = result.Sale.SaleId });
    }
    public async Task<IActionResult> Receipt(int id) { var sale = await salesService.ReceiptAsync(id); return sale is null ? NotFound() : View(sale); }
    public async Task<IActionResult> History() => View(await db.Sales.Include(x => x.Customer).Include(x => x.Cashier).OrderByDescending(x => x.Date).Take(200).AsNoTracking().ToListAsync());
    private async Task PopulateAsync() { ViewBag.Medicines = await db.Medicines.Where(x => x.IsActive && x.QuantityInStock > 0).OrderBy(x => x.Name).AsNoTracking().ToListAsync(); ViewBag.Customers = await db.Customers.OrderBy(x => x.FullName).ToListAsync(); ViewBag.Insurers = await db.Insurers.Where(x => x.IsActive).OrderBy(x => x.InsurerName).ToListAsync(); }
}
