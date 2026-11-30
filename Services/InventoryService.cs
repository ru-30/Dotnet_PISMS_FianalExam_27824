using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Services;

public class InventoryService(ApplicationDbContext db)
{
    public async Task<(bool Success, string? Error)> ReceiveAsync(ReceptionViewModel model)
    {
        if (model.SupplierId is null) return (false, "Supplier is required.");
        if (model.Quantity <= 0 || model.UnitCost <= 0) return (false, "Quantity and unit cost must be positive.");
        if (model.ExpiryDate.Date <= DateTime.Today) return (false, "Stock expiry date must be in the future.");
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var medicine = await db.Medicines.FirstOrDefaultAsync(x => x.MedicineCode == model.MedicineCode && x.IsActive);
            if (medicine is null) return (false, "Medicine was not found.");
            if (!await db.Suppliers.AnyAsync(x => x.SupplierId == model.SupplierId)) return (false, "Supplier was not found.");
            medicine.QuantityInStock += model.Quantity;
            medicine.ExpiryDate = medicine.ExpiryDate < model.ExpiryDate ? model.ExpiryDate : medicine.ExpiryDate;
            db.MedicineBatches.Add(new MedicineBatch { MedicineId = medicine.MedicineId, Quantity = model.Quantity, UnitCost = model.UnitCost, ExpiryDate = model.ExpiryDate.Date, ReceivedDate = DateTime.UtcNow });
            db.StockReceptions.Add(new StockReception { SupplierId = model.SupplierId.Value, MedicineId = medicine.MedicineId, Quantity = model.Quantity, UnitCost = model.UnitCost, ExpiryDate = model.ExpiryDate.Date, Date = DateTime.UtcNow });
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, null);
        }
        catch
        {
            await transaction.RollbackAsync();
            return (false, "The stock reception could not be saved.");
        }
    }

    public Task<List<MedicineBatch>> ExpiringBatchesAsync(DateTime until) => db.MedicineBatches.Include(x => x.Medicine).Where(x => x.Quantity > 0 && x.ExpiryDate <= until).OrderBy(x => x.ExpiryDate).ToListAsync();
}
