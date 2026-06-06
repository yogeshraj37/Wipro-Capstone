using FinanceBillingAnalytics.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Data;
public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<RevenueLeakageLog> RevenueLeakageLogs => Set<RevenueLeakageLog>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Invoice>().HasIndex(i => i.InvoiceNumber).IsUnique();
        builder.Entity<Payment>().HasIndex(p => p.TransactionReference).IsUnique();
        builder.Entity<Payment>().HasOne(p => p.Invoice).WithMany(i => i.Payments).HasForeignKey(p => p.InvoiceId).OnDelete(DeleteBehavior.Restrict);
        
        // The trigger on Invoices is not compatible with SQL Server's OUTPUT clause.
        builder.Entity<Invoice>().ToTable("Invoices", tb =>
        {
            tb.HasTrigger("trg_LogOverdueInvoice");
            tb.UseSqlOutputClause(false);
        });
    }
}
