using FinanceBillingAnalytics.Web.Models;
using FinanceBillingAnalytics.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FinanceBillingAnalytics.Web.Controllers;
[Authorize]
public class InvoicesController : Controller
{
    private readonly IInvoiceRepository _repo; public InvoicesController(IInvoiceRepository repo) => _repo = repo;
    public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());
    public async Task<IActionResult> Details(int id) { var inv = await _repo.GetByIdAsync(id); return inv == null ? NotFound() : View(inv); }
    [Authorize(Roles="Admin")] public IActionResult Create() => View(new Invoice { InvoiceNumber = "INV-" + DateTime.UtcNow.ToString("yyyyMMddHHmm") });
    [HttpPost, Authorize(Roles="Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Invoice invoice)
    {
        if (!ModelState.IsValid) return View(invoice);
        invoice.PaidAmount = 0; invoice.BalanceAmount = invoice.Amount; invoice.Status = InvoiceStatus.Issued; await _repo.AddAsync(invoice); return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles="Admin")] public async Task<IActionResult> Edit(int id) { var inv = await _repo.GetByIdAsync(id); return inv == null ? NotFound() : View(inv); }
    [HttpPost, Authorize(Roles="Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Invoice invoice)
    {
        if (id != invoice.Id) return BadRequest(); if (!ModelState.IsValid) return View(invoice);
        invoice.BalanceAmount = invoice.Amount - invoice.PaidAmount; await _repo.UpdateAsync(invoice); return RedirectToAction(nameof(Index));
    }
    [HttpPost, Authorize(Roles="Admin"), ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id) { await _repo.DeleteAsync(id); return RedirectToAction(nameof(Index)); }
}
