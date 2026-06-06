using FinanceBillingAnalytics.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinanceBillingAnalytics.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        foreach (var role in new[] { "Admin", "FinanceUser" }) 
            if (!await roleManager.RoleExistsAsync(role)) 
                await roleManager.CreateAsync(new IdentityRole(role));
                
        var adminEmail = "admin@financebilling.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Apply MS SQL Server trigger for logging overdue invoices
        if (db.Database.IsRelational())
        {
            try
            {
                var triggerSql = @"
CREATE OR ALTER TRIGGER trg_LogOverdueInvoice
ON Invoices
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO RevenueLeakageLogs(InvoiceId, Reason, LeakageAmount, CreatedAt)
    SELECT i.Id, 'Overdue outstanding invoice detected', i.BalanceAmount, SYSUTCDATETIME()
    FROM inserted i
    WHERE i.DueDate < SYSUTCDATETIME() AND i.BalanceAmount > 0 AND i.Status <> 3;
END;";
                await db.Database.ExecuteSqlRawAsync(triggerSql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error applying SQL Trigger: {ex.Message}");
            }
        }

        if (!db.Invoices.Any())
        {
            db.Invoices.AddRange(
                new Invoice { InvoiceNumber="INV-1001", CustomerName="Acme Pvt Ltd", CustomerEmail="accounts@acme.com", Amount=50000, PaidAmount=0, BalanceAmount=50000, DueDate=DateTime.UtcNow.AddDays(10), Status=InvoiceStatus.Issued },
                new Invoice { InvoiceNumber="INV-1002", CustomerName="BlueStone Services", CustomerEmail="billing@bluestone.com", Amount=75000, PaidAmount=25000, BalanceAmount=50000, DueDate=DateTime.UtcNow.AddDays(-5), Status=InvoiceStatus.PartiallyPaid }
            );
            await db.SaveChangesAsync();
        }
    }
}
