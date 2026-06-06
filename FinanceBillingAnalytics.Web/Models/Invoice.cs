using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FinanceBillingAnalytics.Web.Models;
public class Invoice
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string InvoiceNumber { get; set; } = string.Empty;
    [Required, StringLength(120)] public string CustomerName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(120)] public string CustomerEmail { get; set; } = string.Empty;
    [Column(TypeName="decimal(18,2)")] [Range(1, 9999999)] public decimal Amount { get; set; }
    [Column(TypeName="decimal(18,2)")] public decimal PaidAmount { get; set; }
    [Column(TypeName="decimal(18,2)")] public decimal BalanceAmount { get; set; }
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(15);
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Issued;
    [StringLength(500)] public string? Notes { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
