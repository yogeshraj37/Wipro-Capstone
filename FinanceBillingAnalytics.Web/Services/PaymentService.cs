using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Services;
public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _db;
    public PaymentService(ApplicationDbContext db) => _db = db;
    public async Task<Payment> RecordPaymentAsync(int invoiceId, decimal amount, PaymentMethod method, string reference, string? remarks)
    {
        if (amount <= 0) throw new ArgumentException("Payment amount must be greater than zero.");
        await using var tx = await _db.Database.BeginTransactionAsync();
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == invoiceId) ?? throw new InvalidOperationException("Invoice not found.");
        if (invoice.Status == InvoiceStatus.Cancelled) throw new InvalidOperationException("Cannot pay a cancelled invoice.");
        if (amount > invoice.BalanceAmount) throw new InvalidOperationException("Payment cannot be greater than invoice balance.");
        var payment = new Payment { InvoiceId = invoiceId, Amount = amount, Method = method, TransactionReference = reference.Trim(), Remarks = remarks, PaymentDate = DateTime.UtcNow };
        _db.Payments.Add(payment);
        invoice.PaidAmount += amount;
        invoice.BalanceAmount = invoice.Amount - invoice.PaidAmount;
        invoice.Status = invoice.BalanceAmount == 0 ? InvoiceStatus.Paid : InvoiceStatus.PartiallyPaid;
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return payment;
    }
}
