using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FinanceBillingAnalytics.Web.Models;
public class Payment
{
    public int Id { get; set; }
    [Required] public int InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }
    [Column(TypeName="decimal(18,2)")] [Range(1, 9999999)] public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; } = PaymentMethod.BankTransfer;
    [Required, StringLength(80)] public string TransactionReference { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    [StringLength(300)] public string? Remarks { get; set; }
}
