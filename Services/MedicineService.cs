using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Services;

public class MedicineService(ApplicationDbContext db)
{
    public Task<List<Medicine>> SearchAsync(string? search, string? category) => db.Medicines.AsNoTracking()
        .Where(x => x.IsActive && (string.IsNullOrWhiteSpace(search) || x.Name.Contains(search) || x.MedicineCode.Contains(search)) && (string.IsNullOrWhiteSpace(category) || x.Category == category))
        .OrderBy(x => x.Name).ToListAsync();

    public async Task<Medicine?> GetAsync(string code) => await db.Medicines.Include(x => x.Batches).AsNoTracking().FirstOrDefaultAsync(x => x.MedicineCode == code);

    public async Task<(bool Success, string? Error, Medicine? Medicine)> CreateAsync(MedicineFormViewModel model)
    {
        if (model.ExpiryDate.Date < DateTime.Today) return (false, "Expiry date cannot be earlier than today.", null);
        if (await db.Medicines.AnyAsync(x => x.Name == model.Name && x.ExpiryDate.Date == model.ExpiryDate.Date)) return (false, "A medicine with the same name and expiry date already exists.", null);
        var medicine = new Medicine { MedicineCode = await GenerateCodeAsync(), Name = model.Name.Trim(), Category = model.Category, UnitPrice = model.UnitPrice, QuantityInStock = model.QuantityInStock, ReorderLevel = model.ReorderLevel, ExpiryDate = model.ExpiryDate.Date, PrescriptionOnly = model.PrescriptionOnly };
        db.Medicines.Add(medicine);
        await db.SaveChangesAsync();
        return (true, null, medicine);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(string code, MedicineFormViewModel model)
    {
        var medicine = await db.Medicines.FirstOrDefaultAsync(x => x.MedicineCode == code);
        if (medicine is null) return (false, "Medicine was not found.");
        if (await db.Medicines.AnyAsync(x => x.MedicineCode != code && x.Name == model.Name && x.ExpiryDate.Date == model.ExpiryDate.Date)) return (false, "A medicine with the same name and expiry date already exists.");
        medicine.Name = model.Name.Trim(); medicine.Category = model.Category; medicine.UnitPrice = model.UnitPrice; medicine.ReorderLevel = model.ReorderLevel; medicine.ExpiryDate = model.ExpiryDate.Date; medicine.PrescriptionOnly = model.PrescriptionOnly;
        await db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(string code)
    {
        var medicine = await db.Medicines.FirstOrDefaultAsync(x => x.MedicineCode == code);
        if (medicine is null) return (false, "Medicine was not found.");
        if (medicine.QuantityInStock > 0 || await db.SaleItems.AnyAsync(x => x.MedicineId == medicine.MedicineId)) return (false, "A medicine with stock or sales history cannot be removed.");
        medicine.IsActive = false;
        await db.SaveChangesAsync();
        return (true, null);
    }

    private async Task<string> GenerateCodeAsync()
    {
        var code = $"MED-{Random.Shared.Next(100000, 999999)}";
        while (await db.Medicines.AnyAsync(x => x.MedicineCode == code)) code = $"MED-{Random.Shared.Next(100000, 999999)}";
        return code;
    }
}
