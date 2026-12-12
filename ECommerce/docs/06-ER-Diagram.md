
# E-Commerce Database – ER Diagram

## 1. Entities

- Users
- Categories
- Products
- Carts
- CartItems
- Orders
- OrderItems
- Payments
- Inventory

## 2. Entity Relationships

| Parent Entity | Child Entity | Relationship |
|---|---|---|
| Users | Orders | One-to-Many |
| Users | Carts | One-to-One |
| Categories | Products | One-to-Many |
| Carts | CartItems | One-to-Many |
| Products | CartItems | One-to-Many |
| Orders | OrderItems | One-to-Many |
| Products | OrderItems | One-to-Many |
| Orders | Payments | One-to-One |
| Products | Inventory | One-to-One |

## 3. Inventory Definition

`Inventories` contains `InventoryId`, `ProductId`, `AvailableStock`, `ReorderLevel`, and `LastUpdated`. `ProductId` is unique, making the Product-to-Inventory relationship one-to-one. Both stock and reorder values have non-negative database check constraints.

## 4. ER Diagram

```mermaid
erDiagram
    Users ||--o| Carts : owns
    Users ||--o{ Orders : places
    Categories ||--o{ Products : classifies
    Brands ||--o{ Products : brands
    Products ||--o| Inventories : tracks
    Carts ||--o{ CartItems : contains
    Products ||--o{ CartItems : selected_as
    Orders ||--|{ OrderItems : contains
    Products ||--o{ OrderItems : snapshots
    Orders ||--o| Payments : paid_by

    Users {
        int UserId PK
        string Email UK
        string Role
    }
    Categories {
        int CategoryId PK
        string CategoryName
        bool IsActive
    }
    Brands {
        int BrandId PK
        string BrandName
        bool IsActive
    }
    Products {
        int ProductId PK
        int CategoryId FK
        int BrandId FK
        decimal Price
        bool IsActive
    }
    Carts {
        int CartId PK
        int UserId FK, UK
    }
    CartItems {
        int CartItemId PK
        int CartId FK
        int ProductId FK
        int Quantity
    }
    Inventories {
        int InventoryId PK
        int ProductId FK, UK
        int AvailableStock
        int ReorderLevel
    }
    Orders {
        int OrderId PK
        int UserId FK
        decimal TotalAmount
        string OrderStatus
    }
    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
    Payments {
        int PaymentId PK
        int OrderId FK, UK
        decimal Amount
        string PaymentStatus
    }
```

## Day 7 Verification

The diagram reflects the EF Core model and migration definitions. Live SQL Server schema and data consistency were not re-verified because no SQL Server connection was active. Key and constraint details are recorded in [05-Database-Design.md](./05-Database-Design.md).
