using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Controllers.Api;
[ApiController]
[Route("api/invoices")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class InvoicesApiController : ControllerBase
{
    private readonly ApplicationDbContext _db; public InvoicesApiController(ApplicationDbContext db) => _db = db;
    [HttpGet] public async Task<IActionResult> Get() => Ok(await _db.Invoices.Include(i => i.Payments).ToListAsync());
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) { var inv = await _db.Invoices.Include(i => i.Payments).FirstOrDefaultAsync(i => i.Id == id); return inv == null ? NotFound() : Ok(inv); }
    [HttpPost] [Authorize(Roles="Admin", AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Create(Invoice invoice) { invoice.BalanceAmount = invoice.Amount; _db.Invoices.Add(invoice); await _db.SaveChangesAsync(); return CreatedAtAction(nameof(Get), new { id = invoice.Id }, invoice); }
}
