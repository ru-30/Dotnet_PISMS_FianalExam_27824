using Microsoft.EntityFrameworkCore;
using PISMS_Project.Data;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Services;

public class ReportService(ApplicationDbContext db)
{
    public async Task<SalesReportViewModel> SalesAsync(DateTime start, DateTime end)
    {
        start = start.Date; end = end.Date.AddDays(1);
        var sales = await db.Sales.Include(x => x.Cashier).Include(x => x.Customer).Include(x => x.Items).ThenInclude(x => x.Medicine).AsNoTracking().Where(x => x.Date >= start && x.Date < end).OrderByDescending(x => x.Date).ToListAsync();
        var best = sales.SelectMany(x => x.Items).GroupBy(x => x.Medicine.Name).Select(x => new BestSellerRow(x.Key, x.Sum(i => i.Quantity))).OrderByDescending(x => x.QuantitySold).ToList();
        var cashiers = sales.GroupBy(x => x.Cashier.FullName).Select(x => new CashierSalesRow(x.Key, x.Count(), x.Sum(i => i.Total))).OrderByDescending(x => x.TotalSales).ToList();
        return new SalesReportViewModel { Filter = new ReportFilterViewModel { StartDate = start.Date, EndDate = end.AddDays(-1).Date }, Sales = sales, TotalSales = sales.Sum(x => x.Total), TransactionCount = sales.Count, BestSellers = best, Cashiers = cashiers };
    }
}
