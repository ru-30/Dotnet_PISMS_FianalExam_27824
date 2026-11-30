using System.ComponentModel.DataAnnotations;
using PISMS_Project.Models;

namespace PISMS_Project.ViewModels;

public class MedicineFormViewModel
{
    public string? MedicineCode { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required] public string Category { get; set; } = "Other";
    [Range(1, int.MaxValue)] public int UnitPrice { get; set; }
    [Range(0, int.MaxValue)] public int QuantityInStock { get; set; }
    [Range(0, int.MaxValue)] public int ReorderLevel { get; set; }
    [DataType(DataType.Date)] public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);
    public bool PrescriptionOnly { get; set; }
}

public class ReceptionViewModel
{
    [Required] public int? SupplierId { get; set; }
    [Required] public string MedicineCode { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Range(1, int.MaxValue)] public int UnitCost { get; set; }
    [DataType(DataType.Date)] public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);
}

public class SaleCartItemViewModel
{
    [Required] public string MedicineCode { get; set; } = string.Empty;
    public string MedicineName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int UnitPrice { get; set; }
    public int LineTotal => Quantity * UnitPrice;
    public string? PrescriptionNumber { get; set; }
}

public class SaleViewModel
{
    public List<SaleCartItemViewModel> Items { get; set; } = [];
    public int? CustomerId { get; set; }
    public int? InsurerId { get; set; }
    [Range(0, int.MaxValue)] public int AmountPaid { get; set; }
    public int Total => Items.Sum(x => x.LineTotal);
    public int InsurancePercent { get; set; }
    public int InsuranceCoverage => (int)Math.Round(Total * InsurancePercent / 100m, MidpointRounding.AwayFromZero);
    public int PatientAmount => Total - InsuranceCoverage;
    public int Change => AmountPaid - PatientAmount;
}

public class ReportFilterViewModel
{
    [DataType(DataType.Date)] public DateTime StartDate { get; set; } = DateTime.Today;
    [DataType(DataType.Date)] public DateTime EndDate { get; set; } = DateTime.Today;
    public string ReportType { get; set; } = "daily";
}

public class SalesReportViewModel
{
    public ReportFilterViewModel Filter { get; set; } = new();
    public int TotalSales { get; set; }
    public int TransactionCount { get; set; }
    public List<Sale> Sales { get; set; } = [];
    public List<BestSellerRow> BestSellers { get; set; } = [];
    public List<CashierSalesRow> Cashiers { get; set; } = [];
}

public record BestSellerRow(string MedicineName, int QuantitySold);
public record CashierSalesRow(string CashierName, int TransactionCount, int TotalSales);
