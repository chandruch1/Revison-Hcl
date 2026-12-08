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
- Status: Configuration present; no Angular test cases for Category CRUD were added.

## Angular Category Integration

- Angular version: 22.3.0
- Development API base URL: `https://localhost:7017`
- HTTP launch URL: `http://localhost:5130`
- `provideHttpClient()` is registered in `app.config.ts` and existing providers are preserved.
- `CategoryService` uses `HttpClient` for the real Category endpoints.
- The Category interface matches `CategoryResponseDto`: `categoryId`, `categoryName`, `description`, and `isActive`.
- The standalone Categories component is available at `/categories`.
- The component loads categories, displays ID/name/description/active status, and provides loading and API error states.
- It supports create, update, cancel, and soft-delete operations and refreshes the list after success.
- Form validation requires a category name and applies name/description length limits.

## Angular Build Verification

Executed:

```text
npm run build
```

The Angular build completed successfully.

`ng serve --host localhost --port 4200` completed compilation and then the dev-server process terminated with a native memory-allocation failure, so browser runtime verification could not be completed.

## Automated Frontend Tests

The Angular Vitest suite includes category service and component coverage.

Test locations:

- `Frontend/Frontend/src/app/core/services/category.service.spec.ts`
- `Frontend/Frontend/src/app/features/categories/categories.spec.ts`

Coverage includes:

- Category HTTP GET all, GET by ID, POST, PUT, and DELETE calls.
- Category component creation and category rendering.
- Required-name form validation.
- Create, update, soft-delete, and API error behavior.
- Loading and list refresh behavior.

Verified commands:

```text
npm run build
npm test -- --watch=false
npm test -- --watch=false --include='src/app/features/categories/categories.spec.ts' --include='src/app/core/services/category.service.spec.ts'
```

Verified results:

- Angular build succeeded.
- Full Angular suite: 7 test files passed, 20 tests passed, 0 failed.
- Focused Category suite: 2 test files passed, 12 tests passed, 0 failed.