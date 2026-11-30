using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "PHARMACIST,ADMINISTRATOR")]
public class AlertsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lowStock = await db.Medicines.AsNoTracking().Where(x => x.IsActive && x.QuantityInStock <= x.ReorderLevel).OrderBy(x => x.QuantityInStock).ToListAsync();
        var batches = await db.MedicineBatches.Include(x => x.Medicine).AsNoTracking().Where(x => x.Quantity > 0 && x.ExpiryDate <= DateTime.Today.AddDays(90)).OrderBy(x => x.ExpiryDate).ToListAsync();
        // Match the tuple type declared by Views/Alerts/Index.cshtml.
        return View((lowStock.AsEnumerable(), batches.AsEnumerable()));
    }
}

 
