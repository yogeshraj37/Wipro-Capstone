USE FinanceBillingDb;
INSERT INTO Invoices(InvoiceNumber,CustomerName,CustomerEmail,Amount,PaidAmount,BalanceAmount,DueDate,Status)
VALUES ('INV-1001','Acme Pvt Ltd','accounts@acme.com',50000,0,50000,DATEADD(day,10,SYSUTCDATETIME()),1),
('INV-1002','BlueStone Services','billing@bluestone.com',75000,25000,50000,DATEADD(day,-5,SYSUTCDATETIME()),2);
