using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Services;
using FinanceBillingAnalytics.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Controllers;
[Authorize]
public class PaymentsController : Controller
{
    private readonly ApplicationDbContext _db; private readonly IPaymentService _paymentService;
    public PaymentsController(ApplicationDbContext db, IPaymentService paymentService) { _db = db; _paymentService = paymentService; }
    public async Task<IActionResult> Index() => View(await _db.Payments.Include(p => p.Invoice).OrderByDescending(p => p.Id).ToListAsync());
    public async Task<IActionResult> Create(int invoiceId) { var inv = await _db.Invoices.FindAsync(invoiceId); if (inv == null) return NotFound(); ViewBag.Invoice = inv; return View(new PaymentCreateVm { InvoiceId = invoiceId, Amount = inv.BalanceAmount }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentCreateVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        try { await _paymentService.RecordPaymentAsync(vm.InvoiceId, vm.Amount, vm.Method, vm.TransactionReference, vm.Remarks); return RedirectToAction("Details", "Invoices", new { id = vm.InvoiceId }); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(vm); }
    }
}
