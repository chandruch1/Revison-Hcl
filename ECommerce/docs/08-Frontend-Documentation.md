# Frontend Documentation

## Technology
- Angular
- TypeScript
- CSS
- Angular Router

## Project Setup
- Project Name: ECommerce.Client
- Architecture: Standalone Components
- Routing: Enabled
- Development Server: http://localhost:4200

## Status
Angular standalone application created successfully.

## Components Created

- HeaderComponent – Application branding
- NavbarComponent – Navigation menu
- HomeComponent – Landing page

All components use Angular standalone architecture.

## Angular Component Fundamentals

- Interpolation
- Property binding
- Event binding
- Two-way data binding
- Parent-child communication using Input and Output
- Component lifecycle hooks

## Angular Routing

- Configured Angular standalone routing.
- Created a Home route.
- Configured default route redirection.
- Used RouterOutlet to display routed components.
- Verified navigation using the browser URL.

## Component Communication

- Created ProductCardComponent.
- Used input() to receive parent data.
- Used output() to emit child events.
- Used event binding to handle child events in the parent.
- Verified parent-child communication.

## Frontend Testing Configuration

- Testing framework: Vitest
- Angular testing utility: TestBed
- Test file extension: .spec.ts
- Automated service and component tests cover Categories, Brands, and Products.

## Angular API Integration

- Angular version: 22.3.0
- Development API base URL: `http://localhost:5130` (backend HTTP launch profile).
- HTTP launch URL: `http://localhost:5130`
- `provideHttpClient()` and `provideRouter(routes)` are registered in `app.config.ts`.
- CORS allows the Angular development origin `http://localhost:4200`.
- Categories, Brands, and Products are accessible at `/categories`, `/brands`, and `/products`.
- The Home route displays Product cards from the Product API; the static sample product was removed.
- Each management view retrieves records from its real API and provides create, edit/update, and soft-delete operations with loading, validation, and API error states.
- Category fields follow `CategoryResponseDto`; Brand fields follow `BrandResponseDto`; Product fields follow `ProductResponseDto`.
- The Product form uses the Category API for category selection and the Brand API for the optional brand selection. Requests use the Product DTO fields, including nullable `brandId`.
- Product duplicate names are currently accepted by the existing Product API; no client-only uniqueness rule is imposed.
- Product data loads sequentially from the API endpoints to avoid concurrent connection timeouts observed against the local SQL Server.
- API callback updates mark the views for change detection so results render after asynchronous requests.

## Angular Build Verification

Executed from `Frontend/Frontend`:

```text
$env:NODE_OPTIONS='--max-old-space-size=4096'
$env:NG_BUILD_MAX_WORKERS='1'
npm run build
```

The Angular production build succeeded. The Node heap and Angular worker count were limited explicitly for this environment.

## Automated Frontend Tests

The Angular Vitest suite covers all three API services and management components.

Test locations:

- `Frontend/Frontend/src/app/core/services/category.service.spec.ts`
- `Frontend/Frontend/src/app/core/services/brand.service.spec.ts`
- `Frontend/Frontend/src/app/core/services/product.service.spec.ts`
- `Frontend/Frontend/src/app/features/categories/categories.spec.ts`
- `Frontend/Frontend/src/app/features/brands/brands.spec.ts`
- `Frontend/Frontend/src/app/features/products/products.spec.ts`

Verified commands:

```text
$env:NODE_OPTIONS='--max-old-space-size=4096'
$env:NG_BUILD_MAX_WORKERS='1'
$env:VITEST_MAX_WORKERS='1'
npm test -- --watch=false
```

Verified results:

- Angular build succeeded.
- Full Angular suite: 11 test files passed, 37 tests passed, 0 failed.

The development server was opened in a browser at `http://localhost:4200`. The Home route rendered a temporary Product created through the live API, then that record was soft-deleted. Category create/update/soft-delete, required-name validation, and duplicate-name handling were exercised through the UI. Brand create/update/soft-delete and duplicate-name handling were exercised. Product create/update/soft-delete was exercised, and the category options displayed API-loaded categories.
## Day 5 Checkout UI

- Checkout component loads the real cart and uses a reactive form for delivery address and payment method.
- Order summary displays product names, quantities, unit prices, line totals, and server-calculated cart total.
- Order confirmation displays order ID, status, total, and simulated payment status.
- Order history lists customer orders and provides eligible cancellation.
- Order details route displays the historical order items and delivery address.
- `OrderService` uses Angular `HttpClient`; application code contains no fake order or cart records.

## Day 6 Admin Dashboard and Inventory

- `/dashboard` displays real totals, sales statistics, order statuses, low stock, and product sales.
- `/inventory` displays live inventory, low/out-of-stock counts, stock updates, and positive/negative adjustments.
- Both routes use `adminGuard`.
- `DashboardService` and `InventoryService` use `HttpClient` against the real backend APIs.
- Dashboard uses Angular `signal()` and `computed()` for loading/data state.
- Inventory uses signals for local inventory, counts, loading, success, and error state.
- Components provide loading, empty, success, and API error states.

## Day 7 Integration

- Customer and administrator navigation is role-aware. Administrators can navigate to Dashboard, Categories, Brands, Products, Inventory, and order management; customers see checkout and order history.
- Route guards reject expired sessions, send unauthenticated users to login, and redirect authenticated non-admin users away from admin routes.
- The HTTP interceptor attaches valid JWTs and clears stale authentication after a `401` response.
- `/admin/orders` uses the real order API for admin listing and status changes. Customer `/orders` remains restricted to the authenticated customer's history and cancellation.
- Order history now shows loading and empty states; auth, checkout, and order views display ProblemDetails `detail` when available.

The Day 7 frontend build and regression suite were not successfully re-run after these changes because the machine exhausted process/paging resources while launching Angular/esbuild. The earlier baseline documented above passed; the updated frontend requires a clean rerun before release.