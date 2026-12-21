# Testing Report — Adeel Tech Zone

## Automated tests included

The xUnit project contains checks for:

1. Cart line subtotal arithmetic.
2. Product price range validation (negative prices rejected).
3. Required product name validation.
4. New order defaults (Cash on Delivery, unpaid, pending).
5. Order fulfilment status values.

Run from the repository root:

```powershell
dotnet test AdeelTechZone.Tests/AdeelTechZone.Tests.csproj --configuration Release
```

## Required local integration checks

The following checks require the application running against a SQL Server instance. Record the result and attach screenshots from the student's machine before submission.

| Test | Expected result | Result |
|---|---|---|
| Open storefront | Home page and seeded products render | Not run in this build environment |
| Register customer | Identity account is created and can sign in | Not run in this build environment |
| Customer opens Admin URL | Access denied / redirected; no admin data exposed | Not run in this build environment |
| Admin opens dashboard | Admin-only dashboard renders | Not run in this build environment |
| Add item to cart | Product appears with correct quantity and subtotal | Not run in this build environment |
| Exceed available stock | Cart quantity is limited to current stock | Not run in this build environment |
| Place COD order | Order and order items persist; stock decreases | Not run in this build environment |
| Cancel order as Admin | Stock is restored | Not run in this build environment |
| Submit product review | Only a purchaser can submit; review awaits moderation | Not run in this build environment |
| Approve review | Review appears on product detail page | Not run in this build environment |
| Docker Compose startup | SQL Server becomes healthy and MVC responds on port 8080 | Not run in this build environment |

## Verification limitation

This package was prepared in an environment without the .NET SDK, SQL Server or Docker Engine. Therefore the ASP.NET build, xUnit execution, database integration and Docker smoke test have **not** been run here. Do not mark these checks as passed until they have been executed locally or by GitHub Actions.
