## Test Project Setup

- Solution: ECommerce.slnx
- Test Project: ECommerce.Tests
- Framework: xUnit
- Mocking Library: Moq
- API Project Reference: Added

## Build Status

## Verified Results

- Backend solution build: `dotnet build` from `Backend` succeeded with 0 errors and 8 NU1902/NU1903 package-vulnerability warnings.
- Backend xUnit suite: 13 passed, 0 failed, 0 skipped.
- Angular production build: succeeded.
- Angular Vitest suite: 11 test files and 37 tests passed.
- SQL Server Express was reachable through the configured API. Live create/get/update/delete checks verified persisted Category, Brand, and Product records; each verification record was soft-deleted after the checks.
- API status checks: Category GET/POST/PUT/DELETE returned `200`/`201`/`204`/`204`; Brand returned `200`/`201`/`200`/`200`; Product returned `200`/`201`/`204`/`204`.
- Category duplicate names returned `400`; Brand duplicate names returned `409`; missing IDs returned `404`; invalid Product category/brand references returned `400`.
- Duplicate Product names were accepted by the existing Product API (both create requests returned `201`); no uniqueness rule is implemented for Products.
- CORS preflight for `Origin: http://localhost:4200` returned `204` with `Access-Control-Allow-Origin: http://localhost:4200`.
- Browser UI checks at `http://localhost:4200`: Home rendered a temporary Product from the live API, then it was soft-deleted. Category create/update/soft-delete, required-name validation, and duplicate-name handling passed. Brand create/update/soft-delete and duplicate-name handling passed. Product create/update/soft-delete passed; its category selector displayed API-loaded categories.
- Frontend API-error states were verified in component tests; missing IDs were verified against the live API and service tests.

## Automated Test Suites

### Backend xUnit

Test project: `Backend/ECommerce.Tests`

New test files:

- `Services/CategoryServiceTests.cs`
- `Services/BrandServiceTests.cs`
- `Services/ProductServiceTests.cs`

Command:

```text
dotnet test .\Backend\ECommerce.Tests\ECommerce.Tests.csproj
```

Result: 13 passed, 0 failed, 0 skipped.

The suite verifies get-all/get-by-ID behavior, create/update/delete operations, duplicate and blank-name validation, and category/brand relationship validation.

### Frontend Vitest

Test files:

- `Frontend/Frontend/src/app/core/services/category.service.spec.ts`
- `Frontend/Frontend/src/app/core/services/brand.service.spec.ts`
- `Frontend/Frontend/src/app/core/services/product.service.spec.ts`
- `Frontend/Frontend/src/app/features/categories/categories.spec.ts`
- `Frontend/Frontend/src/app/features/brands/brands.spec.ts`
- `Frontend/Frontend/src/app/features/products/products.spec.ts`

Commands (from `Frontend/Frontend`; worker/heap settings avoid resource exhaustion in this environment):

```text
$env:NODE_OPTIONS='--max-old-space-size=4096'
$env:NG_BUILD_MAX_WORKERS='1'
npm run build
$env:VITEST_MAX_WORKERS='1'
npm test -- --watch=false
```

Results:

- Angular build passed.
- Full suite: 11 test files passed and 37 tests passed.
- No frontend test failures.

## Day 5 Checkout and Order Verification

- Backend xUnit suite after checkout implementation: 16 passed, 0 failed, 0 skipped.
- New checkout tests cover empty cart, server-side total calculation, stock snapshot, and insufficient stock.
- SQL Server migration `20261210024404_AddCheckoutCartAndOrders` applied successfully.
- SQL Server verification found `Users`, `Carts`, `CartItems`, `Inventories`, `Orders`, `OrderItems`, and `Payments`.
- Angular build passed after checkout, order history, and order details components were added.
- Angular Vitest suite passed: 11 test files and 37 tests.

Remaining automated coverage should add transaction rollback, order ownership, eligible cancellation, and ineligible cancellation integration cases.

## Final Authentication and Cart Verification

- Backend suite: 20 passed, 0 failed.
- Frontend suite with constrained workers: 13 test files passed and 40 tests passed.
- Angular production build passed.
- Live customer login returned JWT and Customer role.
- Live admin login returned JWT and Admin role.
- Customer cart and order routes require authentication and use the JWT user ID.
- Category, brand, and product write routes require the Admin role.

## Day 6 Inventory and Dashboard Verification

- Backend solution build passed.
- Backend xUnit suite passed: 26 tests, 0 failed.
- Angular production build passed.
- Angular Vitest suite passed: 17 test files and 46 tests, 0 failed.
- SQL Server migration `20261211025310_AddInventoryManagement` was applied to `ECommerceDB`.
- SQL Server schema verification confirmed `InventoryId`, `ProductId`, `AvailableStock`, `ReorderLevel`, `LastUpdated`, both non-negative check constraints, the primary key, and the unique ProductId index.
- Inventory tests cover retrieval, positive update, negative update rejection, negative adjustment rejection, low stock, and out-of-stock.
- Dashboard tests cover real record calculations, status summaries, low-stock totals, product sales, and the Admin-only controller role.
- Angular tests cover Dashboard/Inventory API services, loading and error states, inventory adjustment validation, and refresh behavior.