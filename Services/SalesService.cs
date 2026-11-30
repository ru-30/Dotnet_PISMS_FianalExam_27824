using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.Models;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Services;

public class SalesService(ApplicationDbContext db)
{
    public async Task<(bool Success, string? Error, Sale? Sale)> ConfirmAsync(SaleViewModel model, int cashierId)
    {
        if (model.Items.Count == 0) return (false, "Add at least one medicine to the cart.", null);
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var insurer = model.InsurerId.HasValue ? await db.Insurers.FirstOrDefaultAsync(x => x.InsurerId == model.InsurerId && x.IsActive) : null;
            if (model.InsurerId.HasValue && insurer is null) return (false, "The selected insurer is not active.", null);
            var sale = new Sale { ReceiptNumber = await GenerateReceiptNumberAsync(), CashierId = cashierId, CustomerId = model.CustomerId, InsurerId = insurer?.InsurerId, InsurancePercent = insurer?.CoveragePercentage ?? 0, AmountPaid = model.AmountPaid, Date = DateTime.UtcNow };
            long total = 0;
            foreach (var requested in model.Items)
            {
                var medicine = await db.Medicines.Include(x => x.Batches).SingleOrDefaultAsync(x => x.MedicineCode == requested.MedicineCode && x.IsActive);
                if (medicine is null) return (false, $"Medicine {requested.MedicineCode} was not found.", null);
                if (requested.Quantity <= 0) return (false, "Quantities must be greater than zero.", null);
                if (medicine.QuantityInStock < requested.Quantity) return (false, $"Insufficient stock for {medicine.Name}. Remaining stock: {medicine.QuantityInStock}.", null);
                if (medicine.PrescriptionOnly && string.IsNullOrWhiteSpace(requested.PrescriptionNumber)) return (false, $"A prescription number is required for {medicine.Name}.", null);
                var batches = medicine.Batches.Where(x => x.Quantity > 0).OrderBy(x => x.ExpiryDate).ToList();
                var remaining = requested.Quantity;
                if (batches.Sum(x => x.Quantity) < remaining) return (false, $"Insufficient batch stock for {medicine.Name}.", null);
                foreach (var batch in batches)
                {
                    if (batch.ExpiryDate.Date < DateTime.Today) continue;
                    var taken = Math.Min(batch.Quantity, remaining);
                    batch.Quantity -= taken;
                    remaining -= taken;
                    if (remaining == 0) break;
                }
                if (remaining > 0) return (false, $"{medicine.Name} has insufficient unexpired stock.", null);
                medicine.QuantityInStock -= requested.Quantity;
                var lineTotal = checked(requested.Quantity * medicine.UnitPrice);
                total += lineTotal;
                sale.Items.Add(new SaleItem { MedicineId = medicine.MedicineId, Quantity = requested.Quantity, UnitPrice = medicine.UnitPrice, LineTotal = lineTotal, PrescriptionNumber = requested.PrescriptionNumber });
            }
            if (total > int.MaxValue) return (false, "The sale total is too large.", null);
            sale.Total = (int)total;
            sale.InsuranceCoverage = (int)Math.Round(total * sale.InsurancePercent / 100m, MidpointRounding.AwayFromZero);
            sale.PatientAmount = sale.Total - sale.InsuranceCoverage;
            if (sale.AmountPaid < sale.PatientAmount) return (false, "Amount paid cannot be lower than the amount due.", null);
            sale.Change = sale.AmountPaid - sale.PatientAmount;
            db.Sales.Add(sale);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, null, sale);
        }
        catch
        {
            await transaction.RollbackAsync();
            return (false, "The sale could not be completed and no stock was changed.", null);
        }
    }

    public Task<Sale?> ReceiptAsync(int id) => db.Sales.Include(x => x.Cashier).Include(x => x.Customer).Include(x => x.Items).ThenInclude(x => x.Medicine).AsNoTracking().FirstOrDefaultAsync(x => x.SaleId == id);

    private async Task<string> GenerateReceiptNumberAsync()
    {
        string number;
        do number = $"RCP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
        while (await db.Sales.AnyAsync(x => x.ReceiptNumber == number));
        return number;
    }
}
