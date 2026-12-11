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