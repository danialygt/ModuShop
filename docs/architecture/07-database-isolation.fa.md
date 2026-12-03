# ۰۷ — ایزوله‌سازی پایگاه‌داده

## مفهوم چیست؟

هر ماژول **مالک دادهٔ خودش** است: DbContext جدا، Schema جدا، Migration/EnsureCreated جدا. اشتراک SQL Server به‌معنی اشتراک Ownership نیست.

## چرا لازم است؟

Ownership داده پیش‌شرط مرز ماژول و استخراج بعدی است. اگر همه به یک جدول مشترک بنویسند، Modular Monolith فرومی‌ریزد.

## چه مشکلی را حل می‌کند؟

- Join و FK بین‌ماژولی
- Transaction پنهان بین‌ماژولی
- گزارش‌گیری که Invariant ماژول را دور می‌زند

## چگونه در ModuShop پیاده شده؟

`ModuleDbContextBase` اسکمای پیش‌فرض را اجباری می‌کند:

```csharp
protected abstract string Schema { get; }
modelBuilder.HasDefaultSchema(Schema);
```

نمونه‌ها:
- `OrderDbContext` → schema `order`
- `PaymentDbContext` → schema `payment`
- `Inventory` persistence → schema `inventory`
- `IdentityDbContext` + `IdentitySeeder` (EnsureCreated)

جداول زیرساختی در **هر** schema ماژول:
- `OutboxMessages`
- `InboxMessages`

هیچ FK بین schemaها تعریف نشده؛ فقط Guidهای متقابل (مثلاً `PaymentTransaction.OrderId`, `StockReservation.OrderId`).

```mermaid
flowchart LR
  subgraph SQLServer
    s1[(identity)]
    s2[(catalog)]
    s3[(inventory)]
    s4[(order)]
    s5[(payment)]
  end
  IdCtx[IdentityDbContext] --> s1
  InvCtx[Inventory DbContext] --> s3
  OrdCtx[OrderDbContext] --> s4
  PayCtx[PaymentDbContext] --> s5
```

## فایل‌های پیاده‌سازی

- `ModuleDbContextBase.cs`
- `OrderDbContext.cs`, `PaymentDbContext.cs`, `*Configurations.cs`
- `DatabaseInitializer.cs`
- `IdentitySeeder.cs`
- `infra/docker/docker-compose.yml` (SQL Server)

## جایگزین‌ها

| رویکرد | وضعیت در ModuShop |
| --- | --- |
| یک DB + schema جدا | انتخاب فعلی |
| Database per module روی instance جدا | نزدیک‌تر به Microservice؛ برای آموزش سنگین‌تر |
| Shared tables | رد شده |

## Trade-offها

یک SQL Server مدیریت را ساده می‌کند؛ اما باید با نظم Schema و ممنوعیت FK از «Shared Database anti-pattern» دوری کرد.

## اشتباهات رایج

- View یا Stored Procedure که چند schema را Join می‌کند و در Domain استفاده می‌شود.
- کپی Entity بین ماژول‌ها به‌جای Id.
- استفاده از EF InMemory برای Integration Testهای رابطه‌ای (در Master Prompt ممنوع؛ Testcontainers ترجیح داده شده).

## تفاوت با Microservices

در Microservice معمولاً Database جدا (حتی vendor جدا) دارید. اینجا جداسازی منطقی Schema است — گام میانی قبل از جداسازی فیزیکی.
