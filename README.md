# Adeel Tech Zone — Full E-Commerce Project

This repository preserves the original React + Vite storefront and adds a database-backed **ASP.NET Core MVC 10** application in `AdeelTechZone.Mvc/`. The MVC version is the academic backend/full-stack implementation; the React app remains available and has not been deleted.

## ASP.NET Core MVC 10 application

**Stack:** C#, ASP.NET Core MVC 10, SQL Server, EF Core Code-First + migrations, ASP.NET Core Identity, Docker, Docker Compose, GitHub Actions.

### Run in Visual Studio
1. Install .NET 10 SDK and SQL Server Express (the default connection targets `localhost\SQLEXPRESS`; edit `appsettings.json` if your instance name differs).
2. Open `AdeelTechZone.Mvc/AdeelTechZone.Mvc.csproj` in Visual Studio.
3. Set it as the startup project and run. The application applies EF Core migrations and seeds the catalogue on startup.
4. To create an administrator, set `ADMIN_EMAIL` and `ADMIN_PASSWORD` environment variables before the first run. Never commit real credentials.

### Run from terminal
```powershell
cd AdeelTechZone.Mvc
dotnet restore
dotnet run
```
Use the local URL printed in the terminal.

### Docker
From the repository root:
```powershell
$env:MSSQL_SA_PASSWORD="Use-A-Strong-Unique-Password!123"
$env:ADMIN_EMAIL="admin@your-store.local"
$env:ADMIN_PASSWORD="Use-A-Strong-Admin-Password!123"
docker compose up --build
```
Open http://localhost:8080. Docker Compose reads the SQL Server password from your environment; do not commit it.

### Automated checks
```powershell
dotnet test AdeelTechZone.Tests/AdeelTechZone.Tests.csproj
```
GitHub Actions builds the preserved React storefront, restores and builds the ASP.NET Core MVC application, runs the automated model tests, and builds the Docker image. EF Core migrations are committed in the repository and applied automatically at MVC startup.

### MVC modules
- Customer registration, login/logout, role-based Admin access and profile editing
- Customer delivery-address management and order history/details
- Product browsing, details, search, category filtering and price sorting
- Session cart, quantity/stock validation, checkout and Cash on Delivery
- Persistent orders, order status tracking and inventory updates on cancellation
- Admin dashboard, product CRUD/visibility, product image upload, category management, customer listing, review moderation and sales reports
- Responsive storefront and Docker packaging

**Azure deployment is intentionally not included** because it was excluded from the instructor's implementation scope for this project.

---

A responsive React + JSX storefront created from the original Adeel Tech Zone student project. It keeps the supplied product images and product ideas, and upgrades the old standalone HTML pages into a component-based application.

## Tech stack
- React + JSX, Vite
- JavaScript ES modules and React hooks (`useState`, `useEffect`, `useMemo`, Context)
- MVC-inspired separation: `models/` (catalogue), `controllers/` (store rules/persistence), `views/` (screens), `components/` (reusable UI)
- Browser `localStorage` for demo cart, accounts, orders and contact messages
- Responsive CSS and Lucide icons

## Run locally
1. Install Node.js 22 or newer from https://nodejs.org/.
2. Open this folder in VS Code (File → Open Folder).
3. Open Terminal → New Terminal.
4. Run:
   ```bash
   npm install
   npm run dev
   ```
5. Open the local URL printed by Vite (usually http://localhost:5173).

## Build for production
```bash
npm run build
npm run preview
```
The production website is generated in `dist/`.

## Publish on GitHub Pages
1. Create a GitHub repository, for example `adeel-tech-zone`.
2. Upload/push the complete contents of this folder to the repository's `main` branch (including `package.json`, `src`, `public`, `vite.config.js`, and `.github`). Do not upload `node_modules` or `dist`.
3. On GitHub open **Settings → Pages** and set **Build and deployment → Source** to **GitHub Actions**.
4. Push to `main`. The workflow in `.github/workflows/deploy.yml` will install dependencies, build the site and deploy it.
5. Wait for the green check in the **Actions** tab. GitHub will show the live Pages URL in the deployment details.

This project uses hash-based routes (`/#/shop`) so client-side pages work on GitHub Pages without server rewrite configuration.

## Demo functionality
- Product listing, category filtering, search and sorting
- Product detail pages and related products
- Add to cart, quantity controls, remove item and persistent cart
- Register/sign-in demo flow and sign-out-ready session storage
- Checkout form with Cash on Delivery as a demo choice
- Demo order records and contact messages saved in the current browser
- Responsive navigation and wishlist toggle

## Important project limitations
This is a **front-end academic demo**, not a production commerce backend. Accounts/passwords, cart, orders and contact messages are stored in browser localStorage and are not secure or shared between devices. No real payment is processed, no email is sent, and no order is sent to a shop. For real customers, replace the demo controller with a secure backend/API, hashed passwords, database, validation and a payment provider. GitHub Pages hosts static front-end files only; it does not run Node/Express servers or databases.

React Native is for native mobile apps, not a browser website. This deliverable is React.js + JSX for the web.

## Project structure
```text
src/
  models/products.js              Product catalogue (Model)
  controllers/storeController.js Cart/account/order demo logic (Controller)
  views/                          Home, Shop, Product, Cart, Auth, Checkout, Info (Views)
  components/                     Header, Footer, ProductCard, shared layout
  context/StoreContext.jsx        Shared cart state
  styles/global.css               Responsive visual design
public/images/                    Supplied project images
legacy-html/                      Original HTML pages retained for reference
.github/workflows/deploy.yml      GitHub Pages deployment workflow
```
