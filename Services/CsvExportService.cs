using System.Text;
using PISMS_Project.Models;

namespace PISMS_Project.Services;

public class CsvExportService
{
    public byte[] Sales(IEnumerable<Sale> sales)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Receipt Number,Date,Cashier,Customer,Total,Insurance Coverage,Patient Amount,Amount Paid,Change");
        foreach (var sale in sales)
        {
            builder.AppendLine(string.Join(',', Escape(sale.ReceiptNumber), sale.Date.ToString("yyyy-MM-dd HH:mm"), Escape(sale.Cashier.FullName), Escape(sale.Customer?.FullName ?? "Walk-in"), sale.Total.ToString(), sale.InsuranceCoverage.ToString(), sale.PatientAmount.ToString(), sale.AmountPaid.ToString(), sale.Change.ToString()));
        }
        return Encoding.UTF8.GetBytes(builder.ToString());
    }

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
