USE FinanceBillingDb;
GO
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
END;
GO
