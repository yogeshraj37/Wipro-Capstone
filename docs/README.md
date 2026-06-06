# Finance & Billing Analytics
Secure finance platform for invoices, payments, revenue leakage tracking, MVC UI, REST API, JWT security, SQL Server, Docker and CI/CD.

## Demo Login
admin@financebilling.com / Admin@123

## Run
1. Update connection string in `FinanceBillingAnalytics.Web/appsettings.json`.
2. Run `dotnet tool install --global dotnet-ef`.
3. Run `dotnet ef migrations add InitialCreate --project FinanceBillingAnalytics.Web`.
4. Run `dotnet ef database update --project FinanceBillingAnalytics.Web`.
5. Run `dotnet run --project FinanceBillingAnalytics.Web`.

## API
Swagger is available in Development at `/swagger`.
