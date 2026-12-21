# E-Commerce System API

A RESTful e-commerce backend built with **ASP.NET Core 8**, **Entity Framework Core** and **SQL Server**. It provides user accounts with JWT authentication, a product catalog with categories and images, a shopping cart that works for both guests and signed-in users, order checkout, and an admin dashboard.

The API exposes two route groups with the same functionality — one for the **web** client (`/api/web/...`) and one for the **mobile** client (`/api/mobile/...`) — so each client can evolve independently.

---

## Features

- **Authentication & users**
  - Register with name, email, phone number, city, address and password
  - Log in with **email or phone number**
  - JWT access tokens + refresh tokens
  - Role-based users (`user`, `admin`) built on ASP.NET Core Identity; roles are seeded automatically on startup
  - International phone number validation (libphonenumber)
- **Catalog**
  - Categories: create, list, update, delete (unique names)
  - Products: create, view, update, activate/deactivate
  - Up to **3 images per product** (`.jpg`, `.jpeg`, `.png`, max 2 MB), stored in `wwwroot/Uploads`
  - Product listing with **pagination, search, category filter and dynamic sorting**
- **Shopping cart**
  - Guest carts tracked by a session cookie; signed-in carts tracked by user
  - Guest cart is **merged** into the user's cart on login
  - Add items, decrease quantity, remove an item, clear the cart
- **Orders**
  - Review the order before checkout, then check out the cart into an order
  - Order numbers like `ORD-1234`; flat shipping fee; Cash on Delivery
  - Order statuses: `PendingPayment`, `Paid`, `Completed`, `Cancelled`
  - Cancel an order, get an order by id
  - "My orders" with **keyset (cursor) pagination**; all orders with offset pagination, search and sorting
- **Admin dashboard**
  - Total users, products, completed orders, revenue and pending orders
  - Period filter: `Today`, `Yesterday`, `Last2Days`, `Last7Days`, `Last30Days`, `ThisMonth`, `ThisYear`
- **Developer experience**
  - Swagger UI with JWT "Authorize" support
  - Consistent JSON response envelope for success and errors

## Tech stack

| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core 8 Web API (C#) |
| Data access | Entity Framework Core 8 (code-first migrations) |
| Database | Microsoft SQL Server |
| Auth | ASP.NET Core Identity, JWT Bearer |
| Docs | Swagger / OpenAPI (Swashbuckle) |
| Other | System.Linq.Dynamic.Core (sorting), libphonenumber-csharp (phone validation) |

## Project structure

```
├── Attributes/          Custom validation attributes (phone number)
├── Context/             EF Core DbContext (MainAppDbContet)
├── Controllers/
│   ├── BaseController.cs   Shared success/error response helpers
│   ├── Web/             Endpoints under /api/web/...
│   └── Mobile/          Endpoints under /api/mobile/...
├── Enum/                CartStatus, OrderStatus, UserRole, DashboardPeriod
├── ExtensionMethods/    IQueryable helpers: pagination, search, sort, filter
├── IServices/           Service interfaces
├── Services/            Business logic (auth, JWT, products, cart, orders, admin, ...)
├── Migrations/          EF Core migrations
├── Models/
│   ├── Identity/        User and Role (ASP.NET Core Identity)
│   ├── DTO/             Input/output data transfer objects
│   ├── Request/         Login and registration requests
│   ├── Response/        API response envelope, pagination, auth, dashboard
│   └── Startup/         Service registration (DI, Swagger, Identity, JWT)
├── QueryFilter/         Query parameters for product and order listing
├── Utility/             Allowed image file extensions
├── wwwroot/Uploads/     Uploaded product images
└── Program.cs           App entry point, role seeding, middleware pipeline
```

The code follows a **Controller → Service → DbContext** layering: controllers handle HTTP and validation, services hold business logic, and EF Core handles persistence.

## Data model

```
User ──< Order ──< OrderItem >── Product >── Categorie
  │                                 │
  ├──< Cart ──< CartItem >──────────┘
  │                                 └──< ProductImage
  └──< RefreshToken
```

- **User / Role** – ASP.NET Core Identity with `Guid` keys; email and phone number are unique.
- **Categorie** – unique name; has many products.
- **Product** – name, description, price, active flag; belongs to a category; up to 3 images.
- **Cart / CartItem** – belongs to a user *or* a guest session id; status `Active`, `Completed` or `Cancelled`.
- **Order / OrderItem** – snapshot of the cart at checkout with subtotal, shipping and total.
- **RefreshToken** – one per user, replaced on each login.

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local install or Docker)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

To run SQL Server in Docker:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrongPassword>" \
  -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

### Configuration

`appsettings.json` is not committed because it holds secrets. Create it from the template, then fill in your connection string and JWT key:

```bash
cp appsettings.example.json appsettings.json
```

You can also keep secrets in [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) instead. The settings look like this:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ECommerceDataBase;User Id=sa;Password=<YourStrongPassword>;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Issuer": "http://localhost:5188",
    "Audience": "http://localhost:5188",
    "EXPIRATION_MINUTES": 60,
    "Key": "<a-long-random-secret-key-at-least-32-characters>"
  },
  "RefreshToken": {
    "EXPIRATION_MINUTES": 120
  }
}
```

Using user secrets instead:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection-string>"
dotnet user-secrets set "Jwt:Key" "<secret-key>"
```

### Run

```bash
git clone https://github.com/ahmed-naeem2/e-commerce-system.git
cd e-commerce-system
dotnet restore
dotnet ef database update   # create the database from the migrations
dotnet run
```

Then open Swagger at **http://localhost:5188/swagger**.

To call protected endpoints, log in, copy the `token` from the response, click **Authorize** in Swagger and paste it.

## API reference

All routes below exist under both `/api/web` and `/api/mobile`. 🔒 = requires a JWT bearer token.

### Account

| Method | Route | Description |
| --- | --- | --- |
| POST | `/Account/Register` | Register a new user (role `user`) |
| POST | `/Account/Login` | Log in with email or phone number; returns access and refresh tokens and merges the guest cart |

### Categories

| Method | Route | Description |
| --- | --- | --- |
| GET | `/Categorie/GetAllCategory` | List all categories |
| POST | `/Categorie` | Create a category |
| PUT | `/Categorie/UpdateCategory/{id}` | Rename a category |
| DELETE | `/Categorie/DeleteCategory/{id}` | Delete a category |

### Products

| Method | Route | Description |
| --- | --- | --- |
| GET | `/Product/List` | Paged product list (see query parameters below) |
| GET | `/Product/{id}` | Product details with category and images |
| POST | `/Product/Addproduct` | Create a product |
| PUT | `/Product/UpdateProduct/{id}` | Update a product (name, description, price, category, active flag) |
| POST | `/Product/UploadImageToProduct/{id}` | Upload an image (`multipart/form-data`, field `image`) |
| DELETE | `/Product/DeletImageProduct/{id}` | Delete a product image |

### Cart

Works for guests (session cookie) and signed-in users.

| Method | Route | Description |
| --- | --- | --- |
| GET | `/Cart` | Get the current cart |
| POST | `/Cart/AddItemToCart` | Add a product (`productId`, `quantity`) |
| PATCH | `/Cart/DecreaseCartItem/{cartItemId}` | Decrease quantity by one (removes the item at zero) |
| DELETE | `/Cart/DeleteCartItem/{cartItemId}` | Remove an item |
| DELETE | `/Cart/DeleteCart` | Clear the cart |

### Orders

| Method | Route | Description |
| --- | --- | --- |
| GET | `/Order/ReviewOrder` 🔒 | Preview the order built from the current cart |
| POST | `/Order/Checkout` 🔒 | Turn the cart into an order |
| GET | `/Order/MyOrders` 🔒 | Current user's orders (cursor pagination) |
| GET | `/Order/GetOrderById/{orderId}` | Order details with items |
| PATCH | `/Order/CancelOrder/{orderId}` | Cancel an order |
| GET | `/Order/GetAllOrders` | All orders (offset pagination, search, sort) |

### Admin

| Method | Route | Description |
| --- | --- | --- |
| GET | `/Admin/Dashboard?period=Last7Days` | Dashboard statistics for the given period |

### Query parameters

**`/Product/List`**

| Parameter | Default | Description |
| --- | --- | --- |
| `PageNumber` | 1 | Page to return |
| `PageSize` | 10 | Items per page (1–50) |
| `Search` | – | Match on product name |
| `FilterByCatogrie` | – | Category name |
| `SortBy` | `Name` | One or more fields with optional direction, e.g. `Price desc,Name` |

**`/Order/GetAllOrders`**: `PageNumber`, `PageSize`, `Search` (order number), `SortBy` (default `CreatedAt`).

**`/Order/MyOrders`**: `pageSize` and an optional cursor (`LastOrderId`, `LastOrderDate`) taken from the previous response. The response includes `hasMore` and the next `cursor`.

## Response format

Every endpoint returns the same envelope:

```json
{
  "isSuccess": true,
  "result": { },
  "errors": null
}
```

On failure:

```json
{
  "isSuccess": false,
  "result": null,
  "errors": [
    { "message": "Email already Used", "statusCode": "400" }
  ]
}
```

## Roadmap

- Role-based authorization (`admin`) for catalog, order management and dashboard endpoints
- Refresh token endpoint to issue new access tokens
- Online payment methods
- Unit and integration tests
