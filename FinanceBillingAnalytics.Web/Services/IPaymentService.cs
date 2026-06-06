using FinanceBillingAnalytics.Web.Models;
namespace FinanceBillingAnalytics.Web.Services;
public interface IPaymentService { Task<Payment> RecordPaymentAsync(int invoiceId, decimal amount, PaymentMethod method, string reference, string? remarks); }
