# Adeel Tech Zone — ASP.NET Core MVC 10

A responsive e-commerce application built with ASP.NET Core MVC 10, C#, SQL Server, EF Core Code First and ASP.NET Core Identity. The original React + Vite storefront remains in the repository as a separate implementation.

## Features

- Customer registration, login and logout using ASP.NET Core Identity
- Role-protected Admin area (`Admin` role) and customer accounts
- Product catalogue, details, search, category filter and sorting
- Session-based shopping cart with live stock checks
- Authenticated checkout with Cash on Delivery (COD)
- Database-backed orders, order items, order history and order detail pages
- Inventory decrement on order placement and restoration when an order is cancelled
- Customer profile and saved delivery addresses
- Verified-purchase reviews with admin moderation
- Admin dashboard, product/image management, categories, customers, order status and sales reports
- SQL Server persistence, EF Core migrations, Docker Compose and GitHub Actions CI

## Requirements

- .NET 10 SDK
- SQL Server 2022 Express / Developer, or SQL Server LocalDB
- Visual Studio 2026 with the ASP.NET and web development workload (optional)
- Docker Desktop (optional, for the container setup)
- Node.js 22 (only to build the preserved React application)

## Run the MVC application locally

1. Ensure the SQL Server service is running. The default connection in `appsettings.json` targets `localhost\SQLEXPRESS`. Change `ConnectionStrings:DefaultConnection` if your SQL Server instance uses another name.
2. Open `AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj` in Visual Studio and set it as the startup project, or run these commands from the repository root:

   ```powershell
   dotnet restore AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj
   dotnet run --project AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj
   ```

3. Open the HTTP/HTTPS address printed in the terminal. On first startup the application applies the committed EF Core migrations and seeds categories, sample products and roles.

## Create the first administrator

The application never ships with a hard-coded administrator password. Set these environment variables before the first startup, then run the application:

```powershell
$env:ADMIN_EMAIL = "admin@adeeltechzone.local"
$env:ADMIN_PASSWORD = "ChangeThis!2026"
dotnet run --project AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj
```

Use your own strong password. The seed process creates the account and assigns the `Admin` role. Once the account has been created, the variables are no longer required. For Visual Studio, set the same variables in the project's launch profile/environment.

## Docker Compose

From the repository root, set a strong SQL Server password and start the stack:

```powershell
$env:MSSQL_SA_PASSWORD = "Use-A-Strong-Unique-Password!2026"
$env:ADMIN_EMAIL = "admin@adeeltechzone.local"
$env:ADMIN_PASSWORD = "ChangeThis!2026"
docker compose up --build
```

Open `http://localhost:8080`. SQL Server data persists in the `sql_data` Docker volume. Stop with `docker compose down`; use `docker compose down -v` only when you intentionally want to delete the database volume.

## Automated checks

```powershell
npm ci
npm run build
dotnet restore AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj
dotnet build AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj --configuration Release
dotnet test AdeelTechZone.Tests/AdeelTechZone.Tests.csproj --configuration Release
docker build -f AdeelTechZone.Mvc/Dockerfile -t adeel-tech-zone .
```

GitHub Actions runs the React production build, MVC Release build, automated tests and Docker image build on pushes to `main` and `feature/final-project-hardening`, and on pull requests to `main`.

## Important scope

Checkout is intentionally **Cash on Delivery**. No online payment provider is connected, so the site does not pretend to charge a card. Azure hosting is not configured. Before a real public launch, configure production secrets and SQL Server, HTTPS, email confirmation, backups, monitoring, rate limiting and a security review.
