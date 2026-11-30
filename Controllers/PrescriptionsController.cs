using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "PHARMACIST,ADMINISTRATOR")]
public class PrescriptionsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search) => View(await db.Prescriptions.Include(x => x.Customer).Where(x => string.IsNullOrWhiteSpace(search) || x.PrescriptionNumber.Contains(search) || x.DoctorName.Contains(search)).OrderByDescending(x => x.PrescriptionDate).AsNoTracking().ToListAsync());
    public async Task<IActionResult> Create() { await PopulateAsync(); return View(new Prescription()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Prescription model)
    {
        await PopulateAsync();
        if (model.Items is null || model.Items.Count == 0) ModelState.AddModelError(nameof(model.Items), "Add at least one medicine to the prescription.");
        else
        {
            if (model.Items.Any(x => x.Quantity <= 0)) ModelState.AddModelError(nameof(model.Items), "Prescription quantities must be greater than zero.");
            if (model.Items.Select(x => x.MedicineId).Distinct().Count() != model.Items.Count) ModelState.AddModelError(nameof(model.Items), "A medicine can only appear once on a prescription.");
            var medicineIds = model.Items.Select(x => x.MedicineId).ToList();
            var validMedicineCount = await db.Medicines.CountAsync(x => x.IsActive && medicineIds.Contains(x.MedicineId));
            if (validMedicineCount != medicineIds.Distinct().Count()) ModelState.AddModelError(nameof(model.Items), "One or more selected medicines are invalid.");
        }
        if (!ModelState.IsValid) return View(model);
        if (await db.Prescriptions.AnyAsync(x => x.PrescriptionNumber == model.PrescriptionNumber)) { ModelState.AddModelError(nameof(model.PrescriptionNumber), "Prescription number already exists."); return View(model); }
        db.Prescriptions.Add(model); await db.SaveChangesAsync(); TempData["Success"] = "Prescription recorded."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Details(int id) { var item = await db.Prescriptions.Include(x => x.Customer).Include(x => x.Items).ThenInclude(x => x.Medicine).FirstOrDefaultAsync(x => x.PrescriptionId == id); return item is null ? NotFound() : View(item); }
    private async Task PopulateAsync()
    {
        ViewBag.Customers = await db.Customers.OrderBy(x => x.FullName).AsNoTracking().ToListAsync();
        ViewBag.Medicines = await db.Medicines.Where(x => x.IsActive).OrderBy(x => x.Name).AsNoTracking().ToListAsync();
    }
}
