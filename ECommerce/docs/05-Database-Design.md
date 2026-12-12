## Database Creation

Database Name: ECommerceDB

Database Engine: Microsoft SQL Server

Status: Created

### SQL Command

CREATE DATABASE ECommerceDB;

### Verification

SELECT DB_NAME() AS CurrentDatabase;
## Day 5 Checkout Tables

Migration: `20261210024404_AddCheckoutCartAndOrders`

- `Users`: customer identity and role information.
- `Carts`: one cart per user.
- `CartItems`: unique cart/product pairs and quantities.
- `Inventories`: unique product stock records.
- `Orders`: customer, date, server-calculated total, status, and delivery address.
- `OrderItems`: order/product quantity and historical unit price.
- `Payments`: one payment per order, method, amount, and status.

The migration applied successfully to `ECommerceDB` on SQL Server Express. Primary keys, foreign keys, unique indexes, and decimal precision were verified.

## Day 6 Inventory Management

Migration `20261211025310_AddInventoryManagement` normalizes the existing inventory table.

| Column | Type | Constraint |
|---|---|---|
| InventoryId | int | Primary key, identity |
| ProductId | int | Unique foreign key to Products.ProductId |
| AvailableStock | int | Non-negative check constraint, default 0 |
| ReorderLevel | int | Non-negative check constraint, default 0 |
| LastUpdated | datetimeoffset | Last inventory mutation timestamp |

The relationship is one-to-one: each active inventory row belongs to exactly one Product and ProductId is unique in Inventories. The migration preserves existing stock values by copying legacy `StockQuantity` into `AvailableStock`.

## Day 7 Relationship and Integrity Review

The current EF Core model and migrations define these relationships:

- `Users` to `Carts`: one-to-one, unique `Carts.UserId`, cascade delete.
- `Users` to `Orders`: one-to-many, restricted user deletion.
- `Categories` to `Products`: one-to-many.
- `Brands` to `Products`: one-to-many; product brand deletion is restricted.
- `Products` to `Inventories`: one-to-one, unique `Inventories.ProductId`, cascade delete.
- `Carts` to `CartItems`: one-to-many, cascade delete; `(CartId, ProductId)` is unique.
- `Products` to `CartItems` and `OrderItems`: foreign keys.
- `Orders` to `OrderItems`: one-to-many, cascade delete.
- `Orders` to `Payments`: one-to-one, unique `Payments.OrderId`, cascade delete.

The model configures decimal precision for product, order, item, and payment amounts. Inventory stock and reorder levels have non-negative SQL check constraints and zero defaults. Unique indexes cover user email, one cart per user, cart/product pairs, one inventory row per product, and one payment per order. The current schema does not declare database check constraints for cart/order item quantities; positive quantities are validated at the API/service layer.

Checkout uses a relational transaction. Stock is decremented with a conditional database update (`AvailableStock >= requested quantity`) so concurrent checkouts cannot both spend the same stock; order, payment, stock changes, and cart clearing commit together. Cancellation uses a serializable transaction while restoring inventory and updating order/payment state.

## Verification Limitations

No SQL Server connection was active during the Day 7 review. The relationships, keys, indexes, and constraints above were inspected in the EF model and migration source, but the deployed database's actual schema, row consistency, migration state, and SQL transaction behavior could not be re-queried. The new API integration suite uses a unique EF InMemory database per factory; it does not substitute for SQL Server verification.

The historical checkout migration still contains development seed statements for a sample customer and initial inventory. Their presence and any existing related data should be reviewed before cleanup; no live data was deleted or altered during this review.