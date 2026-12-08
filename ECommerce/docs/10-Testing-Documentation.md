## Test Project Setup

- Solution: ECommerce.slnx
- Test Project: ECommerce.Tests
- Framework: xUnit
- Mocking Library: Moq
- API Project Reference: Added

## Build Status

## Verified Results

- Backend build: `dotnet build .\Backend\ECommerce.Api\ECommerce.Api.csproj` succeeded with 0 errors. NuGet emitted NU1902/NU1903 vulnerability warnings.
- Backend tests: `dotnet test .\Backend\ECommerce.Tests\ECommerce.Tests.csproj` passed 2/2 tests.
- Angular build: `npm run build` in `Frontend\Frontend` succeeded.
- SQL Server Express: `ECommerceDB` was reachable and contained the Category, Brand, and Product tables.
- Live API server: started with the HTTP launch profile at `http://localhost:5130`.
- Category live checks:
  - GET all: `200`
  - GET by ID: `200`
  - POST create: `201`
  - PUT update: `204`
  - DELETE soft delete: `204`
  - Invalid/duplicate input: `400`
  - Missing ID: `404`
- Brand live create/get/update/soft-delete checks completed.
- Product live create/get/update/soft-delete checks completed.
- Invalid Product category and brand relationships returned `400 Bad Request`.
- CORS preflight for `Origin: http://localhost:4200` returned `204` with `Access-Control-Allow-Origin: http://localhost:4200`.
- Angular dev server compiled but terminated with a native memory-allocation failure before browser route verification could be completed.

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
- `Frontend/Frontend/src/app/features/categories/categories.spec.ts`

Commands:

```text
npm run build
npm test -- --watch=false
npm test -- --watch=false --include='src/app/features/categories/categories.spec.ts' --include='src/app/core/services/category.service.spec.ts'
```

Results:

- Angular build passed.
- Full suite: 7 test files passed and 20 tests passed.
- Focused Category suite: 2 test files passed and 12 tests passed.
- No frontend tests are reported as failed.