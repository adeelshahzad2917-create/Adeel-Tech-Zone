# Application Architecture

## MVC layers
- **Models:** domain entities, validation rules, cart line and checkout view model.
- **Views:** Razor pages for home, catalogue, product detail, cart, checkout, account, orders and admin.
- **Controllers:** Home, Store, Cart, Checkout, Orders, Profile, Reviews and Admin.
- **Data:** EF Core DbContext, seed data and design-time factory.
- **Services:** session-based cart service and dependency-injected application services.

## Main workflows
1. Customer registers and signs in through ASP.NET Core Identity.
2. Customer browses active products, searches, filters by category and sorts by price.
3. Cart operations check available stock and maintain quantities in session.
4. Authenticated checkout rechecks stock against SQL Server inside a database transaction.
5. The order and its item snapshots are saved; stock is reduced; COD payment status starts as Unpaid.
6. Admin updates order status. Cancelling an order restores its item quantities to stock.
7. Verified purchasers can submit a review. Reviews remain hidden until an admin approves them.

## Security and validation
- Passwords are stored by ASP.NET Core Identity using its password hasher.
- Admin endpoints require the Admin role.
- Checkout and order history require authentication and are scoped to the signed-in user.
- Mutating forms use anti-forgery tokens.
- EF Core parameterizes database access.
- Product prices, stock, ratings, names and form fields have server-side validation.
- Admin image upload permits JPG, PNG and WEBP files up to 5 MB.

## Delivery scope
The original React + Vite application remains in the repository. The ASP.NET Core MVC application is a separate runnable app under AdeelTechZone.Mvc/. Azure deployment is excluded from this implementation.
