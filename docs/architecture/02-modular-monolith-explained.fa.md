# ۰۲ — Modular Monolith چیست؟

## مفهوم چیست؟

Modular Monolith معماری‌ای است که **یک Application واحد** را به **ماژول‌های مستقل منطقی** تقسیم می‌کند. هر ماژول مالک Domain، Application، Persistence و API سطح ماژول خودش است، اما همه داخل یک Host اجرا می‌شوند.

## چرا لازم است؟

برای یادگیری مرز ماژول بدون پرداخت هزینهٔ کامل توزیع:
- Isolation ذهنی و کد؛
- امکان استخراج بعدی؛
- حفظ تراکنش محلی قوی داخل هر ماژول.

## چه مشکلی را حل می‌کند؟

تداخل مسئولیت‌ها در Monolith کلاسیک (همه به همه دسترسی دارند) و پیچیدگی زودرس Microservice.

## چگونه در ModuShop پیاده شده؟

هر ماژول چهار پروژه دارد:

```
src/Modules/Order/
  ModuShop.Modules.Order.Domain
  ModuShop.Modules.Order.Application
  ModuShop.Modules.Order.Infrastructure
  ModuShop.Modules.Order.Presentation
```

مثال‌های واقعی Aggregate:
- `CustomerOrder` — سفارش مشتری با `SellerOrderGroup`
- `StockItem` — موجودی با Reserve/Release/Commit
- `PaymentTransaction` — پرداخت با IdempotencyKey

Host فقط ترکیب می‌کند:

```csharp
// ModuleRegistration.cs
services.AddOrderModule(configuration);
services.AddPaymentModule(configuration);
services.AddInventoryModule(configuration);
// ...
```

```mermaid
flowchart LR
  subgraph Host["یک Process"]
    OrdApp[Order.Application]
    InvApi[IInventoryModuleApi]
    PayApi[IPaymentModuleApi]
    OrdApp --> InvApi
    OrdApp --> PayApi
  end
  InvImpl[Inventory.Infrastructure]
  PayImpl[Payment.Infrastructure]
  InvApi -.-> InvImpl
  PayApi -.-> PayImpl
```

## فایل‌های پیاده‌سازی

- `src/Host/ModuShop.Bootstrapper/ModuleRegistration.cs`
- `src/Host/ModuShop.Bootstrapper/EndpointRegistration.cs`
- `src/Modules/*/ModuShop.Modules.*.Infrastructure/*ModuleDependencyInjection.cs`
- `tests/ArchitectureTests/ModuShop.ArchitectureTests/ModuleBoundaryTests.cs`

## جایگزین‌ها

- Layered Monolith بدون ماژول (Presentation/Application/Domain سراسری)
- Vertical Slice بدون مرز ماژول
- Nanoservices / Microservices

## Trade-offها

Modular Monolith پیچیدگی ساختار پروژه را بالا می‌برد (تعداد csproj زیاد) اما پیچیدگی Runtime را پایین نگه می‌دارد. برای آموزش معماری، این تعادل مطلوب است.

## اشتباهات رایج

- ساختن ماژول فقط به‌صورت پوشه، بدون Schema و Contract جدا.
- «Shared Kernel چاق» که همه Domainها را قورت می‌دهد (نگاه کنید به چالش Fat BuildingBlocks).
- فرض اینکه چون یک Process هستیم، می‌توانیم Transaction مشترک بین ماژول‌ها باز کنیم.

## تفاوت با Microservices

استخراج واقعی نیاز به: API شبکه، Serialization پایدار Integration Event، Ownership جداگانه DB، و Observability توزیع‌شده دارد. در Monolith ماژولار این‌ها هنوز in-process و schema-based هستند — آمادهٔ استخراج، نه استخراج‌شده.
