using System;
using System.Threading.Tasks;
using FinanceBillingAnalytics.Web.Data;
using FinanceBillingAnalytics.Web.Models;
using FinanceBillingAnalytics.Web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace FinanceBillingAnalytics.Tests;

public class PaymentServiceTests
{
    private DbContextOptions<ApplicationDbContext> GetInMemoryOptions()
    {
        // Use a unique database name per test to avoid state sharing
        return new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
    }

    [Fact]
    public async Task Payment_Greater_Than_Balance_Should_Fail()
    {
        var options = GetInMemoryOptions();
        using var db = new ApplicationDbContext(options);
        db.Invoices.Add(new Invoice { Id = 1, InvoiceNumber = "INV-T1", CustomerName = "Test", CustomerEmail = "t@test.com", Amount = 1000, PaidAmount = 0, BalanceAmount = 1000 });
        db.SaveChanges();

        var service = new PaymentService(db);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RecordPaymentAsync(1, 1500, PaymentMethod.Card, "TXN1", null));
    }

    [Fact]
    public async Task Payment_With_Zero_Or_Negative_Amount_Should_Fail()
    {
        var options = GetInMemoryOptions();
        using var db = new ApplicationDbContext(options);
        db.Invoices.Add(new Invoice { Id = 2, InvoiceNumber = "INV-T2", CustomerName = "Test", CustomerEmail = "t@test.com", Amount = 1000, PaidAmount = 0, BalanceAmount = 1000 });
        db.SaveChanges();

        var service = new PaymentService(db);
        await Assert.ThrowsAsync<ArgumentException>(() => service.RecordPaymentAsync(2, 0, PaymentMethod.Card, "TXN2", null));
        await Assert.ThrowsAsync<ArgumentException>(() => service.RecordPaymentAsync(2, -100, PaymentMethod.Card, "TXN2", null));
    }

    [Fact]
    public async Task Payment_On_Cancelled_Invoice_Should_Fail()
    {
        var options = GetInMemoryOptions();
        using var db = new ApplicationDbContext(options);
        db.Invoices.Add(new Invoice { Id = 3, InvoiceNumber = "INV-T3", CustomerName = "Test", CustomerEmail = "t@test.com", Amount = 1000, PaidAmount = 0, BalanceAmount = 1000, Status = InvoiceStatus.Cancelled });
        db.SaveChanges();

        var service = new PaymentService(db);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RecordPaymentAsync(3, 500, PaymentMethod.Card, "TXN3", null));
    }

    [Fact]
    public async Task RecordPaymentAsync_Updates_Invoice_Paid_Balance_And_Status_PartiallyPaid()
    {
        var options = GetInMemoryOptions();
        using var db = new ApplicationDbContext(options);
        db.Invoices.Add(new Invoice { Id = 4, InvoiceNumber = "INV-T4", CustomerName = "Test", CustomerEmail = "t@test.com", Amount = 1000, PaidAmount = 0, BalanceAmount = 1000, Status = InvoiceStatus.Issued });
        db.SaveChanges();

        var service = new PaymentService(db);
        var payment = await service.RecordPaymentAsync(4, 400, PaymentMethod.BankTransfer, "TXN4", "Partial payment");

        Assert.NotNull(payment);
        Assert.Equal(400, payment.Amount);
        Assert.Equal("TXN4", payment.TransactionReference);

        var updatedInvoice = await db.Invoices.FindAsync(4);
        Assert.NotNull(updatedInvoice);
        Assert.Equal(400, updatedInvoice.PaidAmount);
        Assert.Equal(600, updatedInvoice.BalanceAmount);
        Assert.Equal(InvoiceStatus.PartiallyPaid, updatedInvoice.Status);
    }

    [Fact]
    public async Task RecordPaymentAsync_Updates_Invoice_Paid_Balance_And_Status_FullyPaid()
    {
        var options = GetInMemoryOptions();
        using var db = new ApplicationDbContext(options);
        db.Invoices.Add(new Invoice { Id = 5, InvoiceNumber = "INV-T5", CustomerName = "Test", CustomerEmail = "t@test.com", Amount = 1000, PaidAmount = 0, BalanceAmount = 1000, Status = InvoiceStatus.Issued });
        db.SaveChanges();

        var service = new PaymentService(db);
        var payment = await service.RecordPaymentAsync(5, 1000, PaymentMethod.Card, "TXN5", "Full payment");

        Assert.NotNull(payment);
        Assert.Equal(1000, payment.Amount);

        var updatedInvoice = await db.Invoices.FindAsync(5);
        Assert.NotNull(updatedInvoice);
        Assert.Equal(1000, updatedInvoice.PaidAmount);
        Assert.Equal(0, updatedInvoice.BalanceAmount);
        Assert.Equal(InvoiceStatus.Paid, updatedInvoice.Status);
    }
}

