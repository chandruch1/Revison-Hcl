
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

## 3. ER Diagram

See the Mermaid ER diagram below.
