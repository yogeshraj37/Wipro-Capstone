using System.ComponentModel.DataAnnotations;
using FinanceBillingAnalytics.Web.Models;
namespace FinanceBillingAnalytics.Web.ViewModels;
public class PaymentCreateVm { public int InvoiceId { get; set; } [Range(1,9999999)] public decimal Amount { get; set; } public PaymentMethod Method { get; set; } [Required, StringLength(80)] public string TransactionReference { get; set; } = ""; public string? Remarks { get; set; } }
