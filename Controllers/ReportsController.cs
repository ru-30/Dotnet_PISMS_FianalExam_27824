using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PISMS_Project.Services;
using PISMS_Project.ViewModels;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "PHARMACIST,ADMINISTRATOR")]
public class ReportsController(ReportService reports, CsvExportService csv) : Controller
{
    public async Task<IActionResult> Index(ReportFilterViewModel? filter)
    {
        filter ??= new ReportFilterViewModel();
        if (filter.EndDate < filter.StartDate) filter.EndDate = filter.StartDate;
        var result = await reports.SalesAsync(filter.StartDate, filter.EndDate);
        result.Filter = filter;
        return View(result);
    }

    [Authorize(Roles = "ADMINISTRATOR")]
    public async Task<IActionResult> Export(DateTime startDate, DateTime endDate)
    {
        var result = await reports.SalesAsync(startDate, endDate < startDate ? startDate : endDate);
        return File(csv.Sales(result.Sales), "text/csv", $"sales-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.csv");
    }
}
