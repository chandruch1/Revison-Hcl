
# API Documentation

## 1. API Overview

- Framework: ASP.NET Core Web API
- .NET Version: 10
- Database: SQL Server
- ORM: Entity Framework Core 10
- API Testing Tool: Scalar
- API Architecture: RESTful API

### Base URL

```text
https://localhost:7017
http://localhost:5130
```

The live HTTP profile used `http://localhost:5130`. The configured HTTPS profile uses `https://localhost:7017`.

## Checkout and Order API

All customer routes accept `X-User-Id` for test ownership; the default is user 1.

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/cart` | Get the customer's cart |
| POST | `/api/cart/items` | Add or update a cart item |
| DELETE | `/api/cart/items/{productId}` | Remove a cart item |
| POST | `/api/orders/checkout` | Create an order and simulated payment |
| GET | `/api/orders` | Get customer order history |
| GET | `/api/orders/{id}` | Get an owned order |
| PATCH | `/api/orders/{id}/status` | Update order status |
| POST | `/api/orders/{id}/cancel` | Cancel an eligible order |

Checkout request:

```json
{
  "deliveryAddress": "123 Test Delivery Street",
  "paymentMethod": "Card"
}
```

The payment flow is simulated; no real gateway is used.

## Authentication API

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/auth/register` | Register a customer |
| POST | `/api/auth/login` | Authenticate and receive a JWT |

Send authenticated requests with `Authorization: Bearer <token>`.

Seed credentials:

- Customer: `customer@ecommerce.local` / `Password123!`
- Admin: `admin@ecommerce.local` / `Admin123!`

---

## 2. Category Management API

### 2.1 Get All Categories

**Endpoint:** `GET /api/categories`

**Description:** Retrieves all active categories.

**Success Response:** `200 OK`

```json
[
  {
    "categoryId": 1,
    "categoryName": "Electronics",
    "description": "Electronic products",
    "isActive": true
  }
]
```

### 2.2 Get Category By ID

**Endpoint:** `GET /api/categories/{id}`

**Description:** Retrieves a category using its ID.

**Success Response:** `200 OK`

**Error Response:** `404 Not Found`

### 2.3 Create Category

**Endpoint:** `POST /api/categories`

**Request Body:**

```json
{
  "categoryName": "Electronics",
  "description": "Electronic products"
}
```

**Success Response:** `201 Created`

### 2.4 Update Category

**Endpoint:** `PUT /api/categories/{id}`

**Request Body:**

```json
{
  "categoryName": "Home Appliances",
  "description": "Home appliance products",
  "isActive": true
}
```

**Success Response:** `200 OK`

**Error Response:** `404 Not Found`

### 2.5 Delete Category

**Endpoint:** `DELETE /api/categories/{id}`

**Description:** Performs a soft delete by setting `IsActive` to false.

**Success Response:** `200 OK`

---

## 3. Product Management API

### 3.1 Get All Products

**Endpoint:** `GET /api/products`

**Description:** Retrieves products.

**Success Response:** `200 OK`

### 3.2 Get Product By ID

**Endpoint:** `GET /api/products/{id}`

**Description:** Retrieves a product using its ID.

**Success Response:** `200 OK`

**Error Response:** `404 Not Found`

### 3.3 Create Product

**Endpoint:** `POST /api/products`

**Request Body:**

```json
{
  "productName": "Samsung Galaxy",
  "description": "Smartphone",
  "price": 25000,
  "categoryId": 1,
  "brandId": null
}
```

**Success Response:** `201 Created`

`brandId` is optional and may be `null`. The Product response DTO includes `productId`, `productName`, `description`, `price`, `categoryId`, `categoryName`, `brandId`, and `isActive`.

### 3.4 Update Product

**Endpoint:** `PUT /api/products/{id}`

**Request Body:**

```json
{
  "productName": "Samsung Galaxy Updated",
  "description": "Updated smartphone",
  "price": 27000,
  "categoryId": 1,
  "brandId": null,
  "isActive": true
}
```

**Success Response:** `200 OK`

### 3.5 Delete Product

**Endpoint:** `DELETE /api/products/{id}`

**Description:** Performs a soft delete by setting `IsActive` to false.

**Success Response:** `200 OK`

---

## 4. Brand Management API

### 4.1 Get All Brands

**Endpoint:** `GET /api/brands`

**Description:** Retrieves all active brands.

**Success Response:** `200 OK`

```json
[
  {
    "brandId": 1,
    "brandName": "Samsung",
    "description": "Electronics brand",
    "isActive": true
  }
]
```

### 4.2 Get Brand By ID

**Endpoint:** `GET /api/brands/{id}`

**Description:** Retrieves a brand using its ID.

**Success Response:** `200 OK`

**Error Response:** `404 Not Found`

### 4.3 Create Brand

**Endpoint:** `POST /api/brands`

**Request Body:**

```json
{
  "brandName": "Samsung",
  "description": "Electronics brand"
}
```

**Success Response:** `201 Created`

### 4.4 Update Brand

**Endpoint:** `PUT /api/brands/{id}`

**Request Body:**

```json
{
  "brandName": "Samsung Electronics",
  "description": "Updated brand description",
  "isActive": true
}
```

**Success Response:** `200 OK`

**Error Responses:**
- `400 Bad Request` – Invalid brand name.
- `404 Not Found` – Brand does not exist.
- `409 Conflict` – Duplicate active brand name.

### 4.5 Delete Brand

**Endpoint:** `DELETE /api/brands/{id}`

**Description:** Performs a soft delete by setting `IsActive` to false.

**Success Response:** `200 OK`

---

## 5. HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 | OK – Request completed successfully |
| 201 | Created – Resource created successfully |
| 400 | Bad Request – Invalid request |
| 404 | Not Found – Resource does not exist |
| 409 | Conflict – Duplicate brand name |

---

## 6. API Testing

API endpoints are documented and tested using Scalar.

**Scalar UI:**

```text
https://localhost:<port>/scalar
```

Verified on 2026-12-09 against the running API at `http://localhost:5130`, backed by the configured SQL Server Express database:

- GET all, GET by ID, POST, PUT, and DELETE were exercised for Categories, Brands, and Products.
- Verification records were read back after create/update and then soft-deleted.
- Category duplicate name returned `400`; Brand duplicate name returned `409`.
- Two Products with the same name were both accepted with `201`; the existing Product service does not enforce name uniqueness.
- Missing Category, Brand, and Product IDs returned `404`.
- Invalid Product category and brand IDs returned `400`.
- CORS preflight from `http://localhost:4200` returned `204` and allowed that origin.

## Verified Status and Payload Behavior

| Endpoint operation | Verified status |
|---|---|
| Category GET all/by ID | `200 OK` |
| Category POST create | `201 Created` |
| Category PUT update | `204 No Content` |
| Category DELETE soft delete | `204 No Content` |
| Category missing ID | `404 Not Found` |
| Category duplicate name / blank name | `400 Bad Request` |
| Brand GET all/by ID | `200 OK` |
| Brand POST create | `201 Created` |
| Brand duplicate name | `409 Conflict` |
| Brand PUT update | `200 OK` |
| Brand DELETE soft delete | `200 OK` |
| Product GET all/by ID | `200 OK` |
| Product POST create | `201 Created` |
| Product PUT update | `204 No Content` |
| Product DELETE soft delete | `204 No Content` |
| Duplicate Product name | `201 Created` (accepted by current API) |
| Product invalid category/brand | `400 Bad Request` |
| Missing Category/Brand/Product ID | `404 Not Found` |
| CORS preflight from Angular | `204 No Content` |

Category, brand, and product repositories only return active records for GET operations. Product create/update accepts nullable `brandId`, as defined by the backend DTOs.

## Automated Test Coverage

Backend Category, Brand, and Product service behavior is covered by xUnit tests under `Backend/ECommerce.Tests/Services/`.

Frontend Category, Brand, and Product API behavior is covered by HTTP service tests; their UI validation and CRUD flows are covered by component tests.

Verified totals:

- Backend xUnit: 13 passed.
- Frontend Vitest: 37 passed across 11 test files.

## Day 6 Admin Inventory and Dashboard API

All routes require a JWT with the `Admin` role.

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/inventory` | Get all inventory |
| GET | `/api/inventory/{productId}` | Get product inventory |
| GET | `/api/inventory/low-stock` | Get low-stock products |
| GET | `/api/inventory/out-of-stock` | Get out-of-stock products |
| PUT | `/api/inventory/{productId}` | Set available stock and reorder level |
| POST | `/api/inventory/{productId}/adjust` | Apply a positive or negative stock adjustment |
| GET | `/api/dashboard/summary` | Get real sales, order, customer, product, status, and stock statistics |

Update request:

```json
{
  "availableStock": 25,
  "reorderLevel": 5
}
```

Adjustment request:

```json
{
  "adjustment": -3
}
```

Negative adjustments are rejected when they would make `AvailableStock` negative. Invalid values return `400`, missing inventory returns `404`, and unauthorized requests return `401` or `403`.
