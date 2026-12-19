# Adeel Tech Zone — ASP.NET Core MVC 10

This is the ASP.NET Core MVC implementation added alongside the existing React + Vite application. Existing React source and brand assets remain intact.

## Prerequisites
- .NET 10 SDK
- SQL Server 2022 or SQL Server LocalDB
- Visual Studio 2026 with ASP.NET and web development workload

## Run with Visual Studio
Open `AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj`, set it as startup project, and run. The default connection uses SQL Server LocalDB.

## Database initialization
The repository CI workflow scaffolds and commits the initial EF Core migration when the MVC project is first pushed. After that migration appears in the branch, start locally with:
```powershell
dotnet run
```
The app applies committed migrations at startup. Do not use EnsureCreated for this migration-managed database.

## Admin setup
Set `ADMIN_EMAIL` and `ADMIN_PASSWORD` environment variables before first run. The seeder creates the Admin role and grants it to that account. Do not commit credentials.

## Features included
- ASP.NET Core Identity registration, login, logout and role-based admin protection
- SQL Server / EF Core data model for users, categories, products, orders and order items
- Catalogue seeding using the existing store's 12 product concepts
- Search, category filtering, sorting, product detail
- Session cart, quantity updates and stock checks
- Authenticated checkout with Cash on Delivery, order persistence and order confirmation
- Admin dashboard, product create/edit/hide, order status updates
- Responsive MVC storefront, Dockerfile and GitHub Actions build workflow

## Production checklist
Configure production secrets and SQL Server, email confirmation, rate limiting, logging/monitoring, backups, payment gateway (if required), and security review. Azure is intentionally not used.