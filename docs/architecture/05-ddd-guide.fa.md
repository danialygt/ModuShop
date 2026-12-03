# ۰۵ — راهنمای DDD در ModuShop

## مفهوم چیست؟

Domain-Driven Design در اینجا یعنی مدل کردن قوانین کسب‌وکار داخل Domain (Aggregate، Entity، Value Object، Domain Event) به‌جای پراکنده‌کردن آن‌ها در Controller و SQL.

## چرا لازم است؟

E-commerce چندفروشنده قوانین واقعی دارد: موجودی کافی، انتقال وضعیت سفارش، Idempotent بودن callback پرداخت، گروه‌بندی اقلام بر اساس Seller.

## چه مشکلی را حل می‌کند؟

Anemic Domain Model — کلاس‌هایی که فقط property دارند و منطق در Serviceهای procedural پخش شده است.

## چگونه در ModuShop پیاده شده؟

### Aggregateها
| Aggregate | فایل | قوانین نمونه |
| --- | --- | --- |
| `CustomerOrder` | `Order.Domain/Entities/CustomerOrder.cs` | Place/Confirm/Cancel؛ گروه‌بندی `SellerOrderGroup` |
| `StockItem` | `Inventory.Domain/Entities/StockItem.cs` | Reserve/Release/Commit؛ جلوگیری از oversell |
| `PaymentTransaction` | `Payment.Domain/Entities/PaymentTransaction.cs` | Initiate + ApplyCallback idempotent |
| `ShoppingCart` | `Cart.Domain/Entities/ShoppingCart.cs` | Snapshot قیمت |
| `ReturnRequest` | `Return.Domain/Entities/ReturnRequest.cs` | State machine مرجوعی |

### Value Object
- `Money` در `BuildingBlocks.Domain/ValueObjects/Money.cs` — مبلغ + Currency

### Domain Event
- `OrderPlacedDomainEvent`, `StockReservedDomainEvent`, `PaymentSucceededDomainEvent`
- Raise از Aggregate با `RaiseDomainEvent`
- Publish پس از `SaveChanges` در `ModuleDbContextBase`

### Base types
- `AggregateRoot<TId>`, `Entity<TId>`, `ValueObject`, `DomainException`, `Result`

```mermaid
classDiagram
  AggregateRoot <|-- CustomerOrder
  AggregateRoot <|-- StockItem
  AggregateRoot <|-- PaymentTransaction
  CustomerOrder *-- SellerOrderGroup
  SellerOrderGroup *-- OrderItem
  StockItem *-- StockReservation
  CustomerOrder --> Money
  PaymentTransaction --> Money
```

## فایل‌های پیاده‌سازی

- `src/BuildingBlocks/ModuShop.BuildingBlocks.Domain/Abstractions/*.cs`
- Domain Events هر ماژول: مثلاً `OrderDomainEvents.cs`, `InventoryDomainEvents.cs`
- Unit tests: `tests/UnitTests/.../OrderTests.cs`, `StockItemTests.cs`, `PaymentTests.cs`

## جایگزین‌ها

- Transaction Script / CRUD services
- Rich Application Service با Domain نازک
- Event Sourcing کامل (عمداً انتخاب نشده)

## Trade-offها

DDD برای هستهٔ Checkout/Inventory/Payment ارزش دارد؛ برای ماژول‌های اسکلت (Audit/Reporting Root) هنوز مدل غنی نشده تا از Over-engineering جلوگیری شود.

## اشتباهات رایج

- گذاشتن EF Attributes روی Domain Entity.
- Public setter روی همه propertyها.
- منطق موجودی در Order module.
- Domain Event که ماژول دیگر را مستقیماً صدا می‌زند.

## تفاوت با Microservices

Aggregateها معمولاً داخل همان Bounded Context می‌مانند. در Microservice هر سرویس یک یا چند Aggregate دارد و نمی‌تواند Aggregate دیگری را در همان Transaction لود کند — دقیقاً همان محدودیتی که اینجا با Schema/Module isolation تمرین می‌شود.
