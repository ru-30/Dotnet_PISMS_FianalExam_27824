using Microsoft.EntityFrameworkCore;
using PISMS_Project.Models;

namespace PISMS_Project.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<MedicineBatch> MedicineBatches => Set<MedicineBatch>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<StockReception> StockReceptions => Set<StockReception>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Insurer> Insurers => Set<Insurer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("users");
        builder.Entity<ApplicationUser>().HasKey(x => x.UserId);
        builder.Entity<ApplicationUser>().HasIndex(x => x.Username).IsUnique();
        builder.Entity<ApplicationUser>().Property(x => x.UserId).HasColumnName("user_id");
        builder.Entity<ApplicationUser>().Property(x => x.Username).HasColumnName("username");
        builder.Entity<ApplicationUser>().Property(x => x.PasswordHash).HasColumnName("password_hash");
        builder.Entity<ApplicationUser>().Property(x => x.PasswordSalt).HasColumnName("password_salt");
        builder.Entity<ApplicationUser>().Property(x => x.Role).HasColumnName("role");
        builder.Entity<ApplicationUser>().Property(x => x.IsActive).HasColumnName("is_active");
        builder.Entity<ApplicationUser>().Property(x => x.CreatedAt).HasColumnName("created_at");

        builder.Entity<Medicine>().ToTable("medicines");
        builder.Entity<Medicine>().Property(x => x.MedicineId).HasColumnName("medicine_id");
        builder.Entity<Medicine>().Property(x => x.MedicineCode).HasColumnName("medicine_code");
        builder.Entity<Medicine>().Property(x => x.QuantityInStock).HasColumnName("quantity_in_stock");
        builder.Entity<Medicine>().Property(x => x.ReorderLevel).HasColumnName("reorder_level");
        builder.Entity<Medicine>().Property(x => x.UnitPrice).HasColumnName("unit_price");
        builder.Entity<Medicine>().Property(x => x.ExpiryDate).HasColumnName("expiry_date");
        builder.Entity<Medicine>().Property(x => x.PrescriptionOnly).HasColumnName("prescription_only");
        builder.Entity<Medicine>().Property(x => x.Name).HasColumnName("name");
        builder.Entity<Medicine>().Property(x => x.Category).HasColumnName("category");
        builder.Entity<Medicine>().Property(x => x.IsActive).HasColumnName("is_active");
        builder.Entity<Medicine>().HasIndex(x => x.MedicineCode).IsUnique();

        builder.Entity<Supplier>().ToTable("suppliers");
        builder.Entity<Supplier>().Property(x => x.SupplierId).HasColumnName("supplier_id");
        builder.Entity<Supplier>().Property(x => x.Name).HasColumnName("name");
        builder.Entity<Supplier>().Property(x => x.Phone).HasColumnName("phone");
        builder.Entity<Supplier>().Property(x => x.Address).HasColumnName("address");
        builder.Entity<Customer>().ToTable("customers");
        builder.Entity<Customer>().Property(x => x.CustomerId).HasColumnName("customer_id");
        builder.Entity<Customer>().Property(x => x.FullName).HasColumnName("full_name");
        builder.Entity<Customer>().Property(x => x.InsuranceNumber).HasColumnName("insurance_number");
        builder.Entity<Insurer>().ToTable("insurers");
        builder.Entity<Insurer>().HasKey(x => x.InsurerId);
        builder.Entity<Insurer>().Property(x => x.InsurerId).HasColumnName("insurer_id");
        builder.Entity<Insurer>().Property(x => x.InsurerName).HasColumnName("name");
        builder.Entity<Insurer>().Property(x => x.CoveragePercentage).HasColumnName("coverage_percent");
        builder.Entity<Insurer>().Property(x => x.IsActive).HasColumnName("is_active");
        builder.Entity<StockReception>().ToTable("stock_receptions");
        builder.Entity<StockReception>().Property(x => x.MedicineId).HasColumnName("medicine_id");
        builder.Entity<StockReception>().Property(x => x.Date).HasColumnName("received_at");
        builder.Entity<StockReception>().Property(x => x.SupplierId).HasColumnName("supplier_id");
        builder.Entity<StockReception>().Property(x => x.Quantity).HasColumnName("quantity");
        builder.Entity<StockReception>().Property(x => x.UnitCost).HasColumnName("unit_cost");
        builder.Entity<StockReception>().Property(x => x.ExpiryDate).HasColumnName("expiry_date");
        builder.Entity<MedicineBatch>().ToTable("medicine_batches");
        builder.Entity<MedicineBatch>().Property(x => x.MedicineId).HasColumnName("medicine_id");
        builder.Entity<MedicineBatch>().Property(x => x.BatchId).HasColumnName("batch_id");
        builder.Entity<MedicineBatch>().Property(x => x.Quantity).HasColumnName("quantity");
        builder.Entity<MedicineBatch>().Property(x => x.ExpiryDate).HasColumnName("expiry_date");
        builder.Entity<MedicineBatch>().Property(x => x.UnitCost).HasColumnName("unit_cost");
        builder.Entity<MedicineBatch>().Property(x => x.ReceivedDate).HasColumnName("received_date");
        builder.Entity<Sale>().ToTable("sales");
        builder.Entity<Sale>().Property(x => x.SaleId).HasColumnName("sale_id");
        builder.Entity<Sale>().Property(x => x.ReceiptNumber).HasColumnName("receipt_number");
        builder.Entity<Sale>().Property(x => x.Date).HasColumnName("sale_date");
        builder.Entity<Sale>().Property(x => x.CustomerId).HasColumnName("customer_id");
        builder.Entity<Sale>().Property(x => x.InsurerId).HasColumnName("insurer_id");
        builder.Entity<Sale>().Property(x => x.Total).HasColumnName("total");
        builder.Entity<Sale>().Property(x => x.InsurancePercent).HasColumnName("insurance_percent");
        // Keep this name aligned with the existing production database and
        // the startup repair in DbInitializer.
        builder.Entity<Sale>().Property(x => x.InsuranceCoverage).HasColumnName("InsuranceCoverage");
        builder.Entity<Sale>().Property(x => x.AmountPaid).HasColumnName("amount_paid");
        builder.Entity<Sale>().Property(x => x.PatientAmount).HasColumnName("patient_payable");
        builder.Entity<Sale>().Property(x => x.Change).HasColumnName("change_amount");
        builder.Entity<Sale>().Property(x => x.CashierId).HasColumnName("cashier_id");
        builder.Entity<SaleItem>().ToTable("sale_items");
        builder.Entity<SaleItem>().Property(x => x.SaleItemId).HasColumnName("sale_item_id");
        builder.Entity<SaleItem>().Property(x => x.SaleId).HasColumnName("sale_id");
        builder.Entity<SaleItem>().Property(x => x.MedicineId).HasColumnName("medicine_id");
        builder.Entity<SaleItem>().Property(x => x.Quantity).HasColumnName("quantity");
        builder.Entity<SaleItem>().Property(x => x.UnitPrice).HasColumnName("unit_price");
        builder.Entity<SaleItem>().Property(x => x.LineTotal).HasColumnName("line_total");
        builder.Entity<SaleItem>().Property(x => x.PrescriptionNumber).HasColumnName("prescription_number");
        builder.Entity<Prescription>().ToTable("prescriptions");
        builder.Entity<Prescription>().Property(x => x.PrescriptionId).HasColumnName("prescription_id");
        builder.Entity<Prescription>().Property(x => x.CustomerId).HasColumnName("customer_id");
        builder.Entity<Prescription>().Property(x => x.DoctorName).HasColumnName("doctor_name");
        builder.Entity<Prescription>().Property(x => x.PrescriptionDate).HasColumnName("prescription_date");
        builder.Entity<Prescription>().Property(x => x.PrescriptionNumber).HasColumnName("prescription_number");
        builder.Entity<Prescription>().Property(x => x.Medicines).HasColumnName("medicines");
        builder.Entity<PrescriptionItem>().ToTable("prescription_items");
        builder.Entity<PrescriptionItem>().Property(x => x.PrescriptionItemId).HasColumnName("prescription_item_id");
        builder.Entity<PrescriptionItem>().Property(x => x.PrescriptionId).HasColumnName("prescription_id");
        builder.Entity<PrescriptionItem>().Property(x => x.MedicineId).HasColumnName("medicine_id");
        builder.Entity<Medicine>().HasIndex(x => x.Name);
        builder.Entity<Medicine>().HasIndex(x => new { x.Name, x.ExpiryDate }).IsUnique();
        builder.Entity<Sale>().HasIndex(x => x.ReceiptNumber).IsUnique();
        builder.Entity<Prescription>().HasIndex(x => x.PrescriptionNumber).IsUnique();
        builder.Entity<Insurer>().Property(x => x.CoveragePercentage).HasDefaultValue(0);
        builder.Entity<Medicine>().Property(x => x.UnitPrice).HasColumnType("int");
        builder.Entity<MedicineBatch>().Property(x => x.UnitCost).HasColumnType("int");

        builder.Entity<MedicineBatch>().HasOne(x => x.Medicine).WithMany(x => x.Batches)
            .HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<StockReception>().HasOne(x => x.Supplier).WithMany(x => x.StockReceptions)
            .HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<StockReception>().HasOne(x => x.Medicine).WithMany(x => x.StockReceptions)
            .HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Sale>().HasOne(x => x.Cashier).WithMany(x => x.Sales)
            .HasForeignKey(x => x.CashierId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Sale>().HasOne(x => x.Customer).WithMany(x => x.Sales)
            .HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Sale>().HasOne(x => x.Insurer).WithMany(x => x.Sales)
            .HasForeignKey(x => x.InsurerId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<SaleItem>().HasOne(x => x.Sale).WithMany(x => x.Items)
            .HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<SaleItem>().HasOne(x => x.Medicine).WithMany(x => x.SaleItems)
            .HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Prescription>().HasOne(x => x.Customer).WithMany(x => x.Prescriptions)
            .HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PrescriptionItem>().HasOne(x => x.Prescription).WithMany(x => x.Items)
            .HasForeignKey(x => x.PrescriptionId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<PrescriptionItem>().HasOne(x => x.Medicine).WithMany(x => x.PrescriptionItems)
            .HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
    }
}
