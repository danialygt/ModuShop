# ۱۶ — Concurrency

## مفهوم چیست؟

کنترل رقابت وقتی چند درخواست هم‌زمان یک Aggregate را تغییر می‌دهند — مثلاً دو Checkout روی آخرین واحد موجودی.

## چرا لازم است؟

بدون کنترل، oversell رخ می‌دهد حتی اگر منطق `QuantityAvailable` درست باشد (خواندن‌های هم‌پوشان).

## چه مشکلی را حل می‌کند؟

Lost update و double-reserve.

## چگونه در ModuShop پیاده شده؟

Optimistic concurrency با `RowVersion` (SQL Server):

| Entity | Configuration |
| --- | --- |
| `StockItem` | `StockItemConfiguration` → `IsRowVersion()` |
| `CustomerOrder` | `OrderConfigurations` |
| `PaymentTransaction` | `PaymentConfiguration` |
| `CheckoutSaga` / `ReturnSaga` | configurations مربوط |
| Cart/Catalog/Pricing/... | RowVersion روی Aggregateها |

در Domain، `StockItem.Reserve` قبل از افزایش `QuantityReserved` موجودی آزاد را چک می‌کند؛ در Persistence، conflict به `DbUpdateConcurrencyException` منجر می‌شود.

تست: `tests/IntegrationTests/.../InventoryConcurrencyTests.cs` (با Docker/Testcontainers؛ در نبود Docker skip).

```mermaid
sequenceDiagram
  participant A as Checkout A
  participant B as Checkout B
  participant S as StockItem row
  A->>S: Read RV=1, avail=1
  B->>S: Read RV=1, avail=1
  A->>S: Reserve OK RV=2
  B->>S: Reserve attempt
  S-->>B: Concurrency conflict
```

## فایل‌های پیاده‌سازی

- `StockItem.cs` + `StockItemConfiguration.cs`
- سایر `*.IsRowVersion()` configurations
- `InventoryConcurrencyTests.cs`

## جایگزین‌ها

- Pessimistic lock (`UPDLOCK`) — throughput کمتر، پیاده‌سازی ساده‌تر برای بعضی سناریوها
- Serial queue per product — پیچیده‌تر

## Trade-offها

Optimistic برای contention متوسط عالی است؛ در contention خیلی بالا retry/backoff لازم است.

## اشتباهات رایج

- چک موجودی بدون RowVersion
- بلعیدن `DbUpdateConcurrencyException` بدون Retry یا پیام واضح به کاربر
- نگه داشتن Aggregate مدت طولانی بین Read و Save

## تفاوت با Microservices

رقابت بین Processهای جدا سخت‌تر است؛ همچنان به version column یا lock توزیع‌شده نیاز دارید. این repo الگوی DB-level را آموزش می‌دهد.
