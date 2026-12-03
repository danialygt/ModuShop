# Workflow: Inventory Concurrency

## هدف

جلوگیری از oversell وقتی دو Checkout هم‌زمان روی آخرین موجودی رقابت می‌کنند.

## سازوکار

1. Domain: `StockItem.Reserve` اگر `QuantityAvailable < quantity` → `inventory.insufficient_stock`
2. Persistence: `RowVersion` روی `StockItem` (`IsRowVersion()`)
3. بازندهٔ race با `DbUpdateConcurrencyException` مواجه می‌شود و باید fail/retry کنترل‌شده کند

```mermaid
flowchart TB
  A[Checkout A] --> R[Read StockItem RV=n]
  B[Checkout B] --> R
  A --> W1[Reserve + Save RV=n+1]
  B --> W2[Save with RV=n]
  W2 --> X[Concurrency conflict]
```

## فایل‌ها

- `StockItem.cs`
- `StockItemConfiguration.cs`
- `IInventoryModuleApi.ReserveAsync`
- `InventoryConcurrencyTests.cs`

## مشاهدهٔ آموزشی

Conflict count و پیام خطای واضح به مشتری («موجودی کافی نیست / رقابت همزمان»).
