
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
  "categoryId": 1
}
```

**Success Response:** `201 Created`

### 3.4 Update Product

**Endpoint:** `PUT /api/products/{id}`

**Request Body:**

```json
{
  "productName": "Samsung Galaxy Updated",
  "description": "Updated smartphone",
  "price": 27000,
  "categoryId": 1,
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

Testing status:
- [x] Category API create/get/update/delete and invalid-input checks
- [x] Product API create/get/update/delete and invalid relationship checks
- [x] Brand API create/get/update/delete checks
- [x] Angular CORS preflight for `http://localhost:4200`

## Verified Status and Payload Behavior

| Endpoint operation | Verified status |
|---|---|
| Category GET all/by ID | `200 OK` |
| Category POST create | `201 Created` |
| Category PUT update | `204 No Content` |
| Category DELETE soft delete | `204 No Content` |
| Category missing ID | `404 Not Found` |
| Category duplicate name / blank name | `400 Bad Request` |
| Product POST create | `201 Created` |
| Product PUT update | `204 No Content` |
| Product DELETE soft delete | `204 No Content` |
| Product invalid category/brand | `400 Bad Request` |
| Brand create/update/delete | Live endpoints verified |

The Product create/update payload now supports optional `brandId`. Category, brand, and product repositories only return active records for GET operations.

## Automated Test Coverage

Backend Category, Brand, and Product service behavior is covered by xUnit tests under `Backend/ECommerce.Tests/Services/`.

Frontend Category API behavior is covered by `CategoryService` HTTP tests, and Category create/update/delete UI behavior is covered by component tests under `Frontend/Frontend/src/app/features/categories/`.

Verified totals:

- Backend xUnit: 13 passed.
- Frontend Vitest: 20 passed across 7 test files.
- Focused Category frontend: 12 passed across 2 test files.
