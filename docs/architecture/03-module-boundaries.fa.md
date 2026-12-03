# ۰۳ — مرزهای ماژول (Module Boundaries)

## مفهوم چیست؟

مرز ماژول تعریف می‌کند **چه چیزی داخل ماژول است** و **چه چیزی فقط از طریق قرارداد عمومی قابل مشاهده است**. داده، قوانین، و Persistence متعلق به ماژول است؛ بقیه فقط Id و DTO/Event می‌بینند.

## چرا لازم است؟

بدون مرز، Modular Monolith فقط نام زیبا روی همان Big Ball of Mud است.

## چه مشکلی را حل می‌کند؟

- نشت وابستگی (Order که مستقیم `InventoryDbContext` را inject می‌کند)
- Coupling ساختاری که استخراج را غیرممکن می‌کند
- نقض Single Ownership روی دادهٔ موجودی/پرداخت

## چگونه در ModuShop پیاده شده؟

### داخل ماژول
```
Presentation → Application → Domain
       ↓            ↓
 Infrastructure (implementations)
```

### بین ماژول‌ها
- Sync: فقط `I*ModuleApi` در `BuildingBlocks.Contracts.ModuleApis`
- Async: فقط `IIntegrationEvent` در `BuildingBlocks.Contracts.IntegrationEvents`
- هیچ ارجاعی از ماژول A به `B.Infrastructure` یا `B.Domain`

مثال مصرف مجاز در `CheckoutProcessManager`:

```csharp
private readonly ICartModuleApi _cart;
private readonly IInventoryModuleApi _inventory;
private readonly IPaymentModuleApi _payment;
```

مثال مالکیت داده:
- موجودی فقط در `StockItem` / schema `inventory`
- سفارش فقط در `CustomerOrder` / schema `order`
- پرداخت فقط در `PaymentTransaction` / schema `payment`

### Enforcement
`ModuleBoundaryTests` و `ArchUnitLayerTests` در `tests/ArchitectureTests`.

```mermaid
flowchart TB
  OrdApp[Order.Application]
  InvContract[IInventoryModuleApi]
  InvInfra[Inventory.Infrastructure]
  InvDb[(schema inventory)]
  OrdApp -->|contract only| InvContract
  InvInfra -->|implements| InvContract
  InvInfra --> InvDb
  OrdApp -.->|FORBIDDEN| InvDb
```

## فایل‌های پیاده‌سازی

- Contracts: `src/BuildingBlocks/ModuShop.BuildingBlocks.Contracts/ModuleApis/*.cs`
- Implementations: مثلاً `InventoryModuleApi.cs`
- Tests: `ModuleBoundaryTests.cs`
- Aggregates مرزی: `CustomerOrder.cs`, `StockItem.cs`, `PaymentTransaction.cs`

## جایگزین‌ها

| الگو | ریسک |
| --- | --- |
| Shared DbContext سراسری | مرز محو می‌شود |
| Internal shared projects بین دو ماژول | coupling پنهان |
| HTTP بین ماژول‌ها داخل همان Host | پیچیدگی بی‌فایده برای Monolith |

## Trade-offها

قراردادهای صریح باعث می‌شود تغییر داخلی ماژول امن‌تر شود، اما برای هر نیاز جدید باید API/Event طراحی شود (نه «فقط یک Join بزن»).

## اشتباهات رایج

- خواندن مستقیم جدول ماژول دیگر برای «گزارش سریع».
- گذاشتن Entity ماژول دیگر داخل Aggregate خودتان.
- FK بین schemaها.

## تفاوت با Microservices

در Microservice مرز با شبکه و Deploy enforce می‌شود. اینجا با Project Reference + Architecture Tests + Schema isolation. اگر تست‌ها حذف شوند، مرز فقط روی کاغذ است.
