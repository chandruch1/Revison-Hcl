# Backend Documentation

## Project Setup

- Framework: ASP.NET Core Web API
- .NET Version: 10
- Project Name: ECommerce.Api
- Solution Name: ECommerce

## Commands Used

- dotnet new sln
- dotnet new webapi
- dotnet sln add
- dotnet run

## Status

API project created successfully.

## Database Configuration

- Database: SQL Server
- Instance: .\SQLEXPRESS
- Database Name: ECommerceDB
- ORM: Entity Framework Core 10
- DbContext: AppDbContext
- Authentication: Windows Authentication

## Dependency Injection

AppDbContext is registered using AddDbContext in Program.cs.

## Checkout and Order Management

The checkout workflow uses `CartService` and `OrderService` with EF Core:

- Cart CRUD operations validate positive quantities and inventory availability.
- Checkout loads live cart items, snapshots the current product price, calculates the server-side total, creates order and payment records, clears the cart, and decrements inventory.
- Relational database checkout and cancellation operations execute inside SQL transactions.
- Orders and order items preserve the historical unit price.
- Cancellation restores inventory and changes payment status to `Refunded` for eligible orders.
- Controllers isolate customer data with `X-User-Id`; the migration seeds test customer ID 1.

## Authentication

- `POST /api/auth/register` creates a Customer account with PBKDF2 password hashing.
- `POST /api/auth/login` validates credentials and returns a signed JWT.
- JWT validation uses issuer, audience, lifetime, and signing-key checks.
- Cart and order routes require authentication.
- Product, category, and brand write operations require the Admin role.


---

# Category Management

## Overview

Category Management allows the administrator to create, view, update, and deactivate product categories.

### Category Entity

Model: `Category.cs`

| Property | Data Type | Description |
|---|---|---|
| CategoryId | int | Primary key |
| CategoryName | string | Category name |
| Description | string? | Optional description |
| IsActive | bool | Category active status |
| Products | ICollection<Product> | Related products |

### DTOs

Location: `DTOs/Categories/`

- `CreateCategoryDto` – Category creation request.
- `UpdateCategoryDto` – Category update request.
- `CategoryResponseDto` – Category response data.

### Backend Architecture

Controller → Service → Repository → AppDbContext → SQL Server

**Repository**
- `ICategoryRepository`
- `CategoryRepository`

**Service**
- `ICategoryService`
- `CategoryService`

**Controller**
- `CategoriesController`

### Business Logic

- Category name is required.
- Duplicate category names are checked.
- Only active categories are returned by the repository.
- Updating a category modifies its existing details.
- Deleting a category performs a soft delete by setting `IsActive = false`.

### API Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/categories` | Get all categories |
| GET | `/api/categories/{id}` | Get category by ID |
| POST | `/api/categories` | Create category |
| PUT | `/api/categories/{id}` | Update category |
| DELETE | `/api/categories/{id}` | Deactivate category |

---

# Product Management

## Overview

Product Management allows the administrator to create, view, update, and deactivate products.

### Product Entity

Model: `Product.cs`

| Property | Data Type | Description |
|---|---|---|
| ProductId | int | Primary key |
| ProductName | string | Product name |
| Description | string? | Product description |
| Price | decimal | Product price |
| CategoryId | int | Category foreign key |
| BrandId | int? | Optional brand foreign key |
| IsActive | bool | Product active status |
| Category | Category | Related category |
| Brand | Brand? | Optional related brand |

### DTOs

Location: `DTOs/Products/`

- `CreateProductDto` – Product creation request.
- `UpdateProductDto` – Product update request.
- `ProductResponseDto` – Product response data.

### Backend Architecture

Controller → Service → Repository → AppDbContext → SQL Server

**Repository**
- `IProductRepository`
- `ProductRepository`

**Service**
- `IProductService`
- `ProductService`

**Controller**
- `ProductsController`

### Business Logic

- Product name is required.
- Product price must be greater than zero.
- Product must belong to an active category.
- Product can optionally belong to a brand.
- Updating a product modifies its existing details.
- Deleting a product performs a soft delete by setting `IsActive = false`.

### API Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Deactivate product |

---

# Brand Management

## Overview

Brand Management allows the administrator to create, view, update, and deactivate product brands.

### Brand Entity

Model: `Brand.cs`

| Property | Data Type | Description |
|---|---|---|
| BrandId | int | Primary key |
| BrandName | string | Brand name |
| Description | string? | Optional description |
| IsActive | bool | Brand active status |
| Products | ICollection<Product> | Related products |

### DTOs

Location: `DTOs/Brands/`

- `CreateBrandDto` – Brand creation request.
- `UpdateBrandDto` – Brand update request.
- `BrandResponseDto` – Brand response data.

### Backend Architecture

Controller → Service → Repository → AppDbContext → SQL Server

**Repository**
- `IBrandRepository`
- `BrandRepository`

**Service**
- `IBrandService`
- `BrandService`

**Controller**
- `BrandsController`

### Business Logic

- Brand name is required.
- Duplicate active brand names are not allowed.
- Only active brands are returned by the repository.
- Updating a brand modifies its existing details.
- Deleting a brand performs a soft delete by setting `IsActive = false`.

### API Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/brands` | Get all brands |
| GET | `/api/brands/{id}` | Get brand by ID |
| POST | `/api/brands` | Create brand |
| PUT | `/api/brands/{id}` | Update brand |
| DELETE | `/api/brands/{id}` | Deactivate brand |

---

## Implementation Status

| Module | Entity | Repository | Service | Controller |
|---|---|---|---|---|
| Category | Completed | Completed | Completed | Completed |
| Product | Completed | Completed | Completed | Completed |
| Brand | Completed | Completed | Completed | Completed |

## Verification Completed

- `dotnet build` from `Backend` succeeded with 0 errors.
- SQL Server Express database `ECommerceDB` was reached through the running API at `http://localhost:5130`; GET requests returned data and live test records were created, read back, updated, and soft-deleted.
- The HTTP launch profile was used for API verification. CORS preflight for `http://localhost:4200` returned `204` and the matching `Access-Control-Allow-Origin` header.
- NuGet reported NU1902 and NU1903 warnings for `System.Security.Cryptography.Pkcs` 9.0.11; these did not prevent the build.

## Automated Backend Tests

The `ECommerce.Tests` xUnit project contains service-level coverage for the available management modules.

Test locations:

- `Backend/ECommerce.Tests/Services/CategoryServiceTests.cs`
- `Backend/ECommerce.Tests/Services/BrandServiceTests.cs`
- `Backend/ECommerce.Tests/Services/ProductServiceTests.cs`

Coverage includes:

- Get-all and get-by-ID behavior.
- Create and update mapping and trimming.
- Blank-name and duplicate-name validation.
- Invalid category and brand relationship validation.
- Update and soft-delete repository calls.

Verified command:

```text
dotnet test .\Backend\ECommerce.Tests\ECommerce.Tests.csproj
```

Verified result: 13 tests passed, 0 failed, 0 skipped.

## Day 6 Inventory and Dashboard

The existing inventory entity and SQL table are reused and normalized to the revision-plan fields:

- `AvailableStock`
- `ReorderLevel`
- `LastUpdated`

New architecture:

- Inventory: `IInventoryRepository` → `IInventoryService` → `InventoryController`
- Dashboard: `IDashboardRepository` → `IDashboardService` → `DashboardController`

Inventory operations validate negative values and prevent adjustments that would produce negative stock. Checkout decrements `AvailableStock`; eligible cancellation restores it. New products receive an inventory row with zero stock.

The dashboard calculates totals and statistics from SQL Server data using EF Core LINQ, including non-cancelled sales, order counts/status groups, active product/customer counts, low stock, and product sales.

Both inventory and dashboard controllers require `Admin` role authorization.

## Day 7 API Integration and Security

- Central exception handling now returns ASP.NET Core `ProblemDetails`; unexpected failures use a generic client detail while the exception is logged server-side.
- Validation and handled API errors use `application/problem+json`. Domain conflicts are `409`, invalid requests/business rules `400`, missing resources `404`, unauthenticated requests `401`, and role/ownership denials `403`.
- Registration now returns `201 Created`; login returns `200 OK`. Category, Brand, and Product update/delete operations use `204 No Content`.
- Customer cart and order access derives the user ID from the validated JWT name-identifier claim. Missing or invalid identity claims no longer fall back to a fixed customer.
- Order status changes and all-order retrieval are Admin-only. Cancellation remains a separate operation so inventory restoration and payment-refund state cannot be bypassed by setting an order status directly.
- DTOs validate required names, lengths, positive identifiers/prices/quantities, checkout fields, and supported order statuses.
- Checkout uses atomic conditional stock decrements inside a relational transaction. Cancellation runs in a serializable transaction.
- Structured `ILogger` events record registration/auth outcomes, checkout, order-status changes, cancellations, and server-side exceptions without logging credentials or customer contact data.

## Day 7 Test Status

`Backend/ECommerce.Tests` now includes `WebApplicationFactory` API workflow tests using a unique EF InMemory database per test factory. The full xUnit suite passed with 31 tests and no failures. This verifies HTTP behavior and isolated workflows; SQL Server-specific transaction and schema behavior still requires a live test database.
