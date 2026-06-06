using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FinanceBillingAnalytics.Web.Models;
public class RevenueLeakageLog
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    [StringLength(250)] public string Reason { get; set; } = string.Empty;
    [Column(TypeName="decimal(18,2)")] public decimal LeakageAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
