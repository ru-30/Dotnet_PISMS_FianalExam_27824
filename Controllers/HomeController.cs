using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;

namespace PISMS_Project.Controllers;

[Authorize]
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalMedicines = await db.Medicines.CountAsync(x => x.IsActive);
        ViewBag.TotalStock = await db.Medicines.Where(x => x.IsActive).SumAsync(x => (int?)x.QuantityInStock) ?? 0;
        ViewBag.TodaySales = await db.Sales.Where(x => x.Date.Date == DateTime.UtcNow.Date).SumAsync(x => (int?)x.PatientAmount) ?? 0;
        ViewBag.Customers = await db.Customers.CountAsync();
        ViewBag.Suppliers = await db.Suppliers.CountAsync();
        ViewBag.LowStock = await db.Medicines.CountAsync(x => x.IsActive && x.QuantityInStock <= x.ReorderLevel);
        ViewBag.Expiring = await db.MedicineBatches.CountAsync(x => x.Quantity > 0 && x.ExpiryDate <= DateTime.Today.AddDays(90));
        ViewBag.RecentSales = await db.Sales.Include(x => x.Customer).OrderByDescending(x => x.Date).Take(5).AsNoTracking().ToListAsync();
        ViewBag.RecentReceptions = await db.StockReceptions.Include(x => x.Supplier).Include(x => x.Medicine).OrderByDescending(x => x.Date).Take(5).AsNoTracking().ToListAsync();
        ViewBag.UserName = User.Identity?.Name;
        return View();
    }

    public IActionResult Error() => View();
}
