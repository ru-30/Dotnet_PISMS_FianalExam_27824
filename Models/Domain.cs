using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PISMS_Project.Models;

public static class MedicineCategories
{
    public static readonly string[] All = ["Antibiotic", "Painkiller", "Vitamin", "Antimalarial", "Other"];
}

public class ApplicationUser
{
    [Key] public int UserId { get; set; }
    [Required, StringLength(50)] public string Username { get; set; } = string.Empty;
    public byte[] PasswordHash { get; set; } = [];
    public byte[] PasswordSalt { get; set; } = [];
    [NotMapped] public string FullName { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = "Cashier";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

public class Medicine
{
    [Key] public int MedicineId { get; set; }
    [Required, StringLength(20)] public string MedicineCode { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(40)] public string Category { get; set; } = "Other";
    [Range(1, int.MaxValue)] public int UnitPrice { get; set; }
    [Range(0, int.MaxValue)] public int QuantityInStock { get; set; }
    [Range(0, int.MaxValue)] public int ReorderLevel { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool PrescriptionOnly { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<MedicineBatch> Batches { get; set; } = new List<MedicineBatch>();
    public ICollection<StockReception> StockReceptions { get; set; } = new List<StockReception>();
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
}

public class MedicineBatch
{
    [Key] public int BatchId { get; set; }
    public int MedicineId { get; set; }
    [Range(0, int.MaxValue)] public int Quantity { get; set; }
    public DateTime ExpiryDate { get; set; }
    [Range(1, int.MaxValue)] public int UnitCost { get; set; }
    public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;
    public Medicine Medicine { get; set; } = null!;
}

public class Supplier
{
    [Key] public int SupplierId { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, Phone, StringLength(30)] public string Phone { get; set; } = string.Empty;
    [Required, StringLength(250)] public string Address { get; set; } = string.Empty;
    public ICollection<StockReception> StockReceptions { get; set; } = new List<StockReception>();
}

public class StockReception
{
    [Key] public int ReceptionId { get; set; }
    public int SupplierId { get; set; }
    public int MedicineId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Range(1, int.MaxValue)] public int UnitCost { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public Supplier Supplier { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}

public class Customer
{
    [Key] public int CustomerId { get; set; }
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, Phone, StringLength(30)] public string Phone { get; set; } = string.Empty;
    [StringLength(80)] public string? InsuranceNumber { get; set; }
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}

public class Insurer
{
    [Key] public int InsurerId { get; set; }
    [Required, StringLength(150)] public string InsurerName { get; set; } = string.Empty;
    [Range(0, 100)] public int CoveragePercentage { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

public class Sale
{
    [Key] public int SaleId { get; set; }
    [Required, StringLength(30)] public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public int CashierId { get; set; }
    public int? CustomerId { get; set; }
    public int? InsurerId { get; set; }
    [Range(0, int.MaxValue)] public int Total { get; set; }
    [Range(0, 100)] public int InsurancePercent { get; set; }
    [Range(0, int.MaxValue)] public int InsuranceCoverage { get; set; }
    [Range(0, int.MaxValue)] public int PatientAmount { get; set; }
    [Range(0, int.MaxValue)] public int AmountPaid { get; set; }
    [Range(0, int.MaxValue)] public int Change { get; set; }
    public ApplicationUser Cashier { get; set; } = null!;
    public Customer? Customer { get; set; }
    public Insurer? Insurer { get; set; }
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}

public class SaleItem
{
    [Key] public int SaleItemId { get; set; }
    public int SaleId { get; set; }
    public int MedicineId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Range(1, int.MaxValue)] public int UnitPrice { get; set; }
    [Range(0, int.MaxValue)] public int LineTotal { get; set; }
    [StringLength(40)] public string? PrescriptionNumber { get; set; }
    public Sale Sale { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}

public class Prescription
{
    [Key] public int PrescriptionId { get; set; }
    public int CustomerId { get; set; }
    [Required, StringLength(150)] public string DoctorName { get; set; } = string.Empty;
    public DateTime PrescriptionDate { get; set; } = DateTime.Today;
    [Required, StringLength(40)] public string PrescriptionNumber { get; set; } = string.Empty;
    public string? Medicines { get; set; }
    public Customer Customer { get; set; } = null!;
    public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
}

public class PrescriptionItem
{
    [Key] public int PrescriptionItemId { get; set; }
    public int PrescriptionId { get; set; }
    public int MedicineId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    public Prescription Prescription { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}
