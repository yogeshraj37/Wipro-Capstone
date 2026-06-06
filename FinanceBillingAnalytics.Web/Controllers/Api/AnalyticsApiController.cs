using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Controllers.Api;
[ApiController]
[Route("api/analytics")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class AnalyticsApiController : ControllerBase
{
    private readonly ApplicationDbContext _db; public AnalyticsApiController(ApplicationDbContext db) => _db = db;
    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var invoices = await _db.Invoices.ToListAsync();
        return Ok(new { totalBilled = invoices.Sum(x => x.Amount), totalCollected = invoices.Sum(x => x.PaidAmount), outstanding = invoices.Sum(x => x.BalanceAmount), overdue = invoices.Count(x => x.DueDate < DateTime.UtcNow && x.Status != InvoiceStatus.Paid) });
    }
}
