using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace FinanceBillingAnalytics.Web.Repositories;
public class InvoiceRepository : IInvoiceRepository
{
    private readonly ApplicationDbContext _db;
    public InvoiceRepository(ApplicationDbContext db) => _db = db;
    public Task<List<Invoice>> GetAllAsync() => _db.Invoices.Include(i => i.Payments).OrderByDescending(i => i.Id).ToListAsync();
    public Task<Invoice?> GetByIdAsync(int id) => _db.Invoices.Include(i => i.Payments).FirstOrDefaultAsync(i => i.Id == id);
    public async Task AddAsync(Invoice invoice) { _db.Invoices.Add(invoice); await _db.SaveChangesAsync(); }
    public async Task UpdateAsync(Invoice invoice) { _db.Invoices.Update(invoice); await _db.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var inv = await _db.Invoices.FindAsync(id); if (inv != null) { _db.Invoices.Remove(inv); await _db.SaveChangesAsync(); } }
}
