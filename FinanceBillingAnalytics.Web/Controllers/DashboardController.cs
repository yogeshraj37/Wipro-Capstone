using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Controllers;
[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db; public DashboardController(ApplicationDbContext db) => _db = db;
    public async Task<IActionResult> Index()
    {
        var invoices = await _db.Invoices.ToListAsync();
        ViewBag.TotalBilled = invoices.Sum(i => i.Amount); 
        ViewBag.TotalCollected = invoices.Sum(i => i.PaidAmount); 
        ViewBag.TotalOutstanding = invoices.Sum(i => i.BalanceAmount);
        ViewBag.OverdueCount = invoices.Count(i => i.DueDate.Date < DateTime.UtcNow.Date && i.Status != InvoiceStatus.Paid);
        
        var leakageLogs = await _db.RevenueLeakageLogs
            .OrderByDescending(l => l.CreatedAt)
            .Take(15)
            .ToListAsync();
        ViewBag.LeakageLogs = leakageLogs;
        
        return View(invoices);
    }
}
