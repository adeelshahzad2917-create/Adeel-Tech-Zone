# Assignment Requirements Traceability

| Requirement area | Implementation in this repository | Evidence / entry point |
|---|---|---|
| ASP.NET Core MVC and C# | MVC 10 web application | `AdeelTechZone.Mvc/` |
| HTML, CSS, JavaScript, Bootstrap | Razor views, responsive CSS, Bootstrap CDN, small JS enhancement | `Views/`, `wwwroot/` |
| SQL Server database | EF Core SQL Server provider | `Data/ApplicationDbContext.cs`, `appsettings.json` |
| Code First and migrations | Committed EF Core migrations; migrate on startup | `Migrations/`, `Program.cs` |
| Customer and Admin roles | ASP.NET Core Identity roles and role-protected controller | `Program.cs`, `Data/SeedData.cs`, `Controllers/AdminController.cs` |
| Product catalogue | Listing, details, search, category filter and sorting | `Controllers/StoreController.cs`, `Views/Store/` |
| Shopping cart | Session cart, quantity and stock validation | `Models/CartService.cs`, `Controllers/CartController.cs` |
| Checkout and order processing | Authenticated COD checkout, persisted orders and order items | `Controllers/CheckoutController.cs` |
| Customer profile and orders | Profile, addresses, order history and details | `Controllers/ProfileController.cs`, `Controllers/OrdersController.cs` |
| Reviews | Verified-purchase review submission and admin moderation | `Controllers/ReviewsController.cs`, `Controllers/AdminController.cs` |
| Admin product/category/inventory management | Admin dashboard, product create/edit/hide, categories, order status and stock updates | `Controllers/AdminController.cs`, `Views/Admin/` |
| Sales reports | Sales totals and product-wise revenue/units | `Controllers/AdminController.cs`, `Views/Admin/Reports.cshtml` |
| Docker and Compose | Multi-stage MVC image and SQL Server + web services | `AdeelTechZone.Mvc/Dockerfile`, `docker-compose.yml` |
| GitHub Actions CI/CD | React build, MVC build/tests and Docker image build | `.github/workflows/dotnet.yml` |
| Automated tests | Model validation, cart arithmetic and order defaults/status tests | `AdeelTechZone.Tests/` |
| ER diagram and documentation | Database ERD, architecture and this traceability map | `docs/` |

## Scope notes

- Checkout supports Cash on Delivery. No online payment gateway is configured, and the application does not simulate a successful card charge.
- Azure is not used. The GitHub Pages workflow publishes only the preserved static React storefront; it does not host the ASP.NET Core MVC application or its SQL Server database.
- A live hosted MVC URL, production database, and production credentials must be supplied by the student/hosting provider if the instructor requires public deployment.
