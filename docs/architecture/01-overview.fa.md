# ۰۱ — نمای کلی معماری ModuShop

## مفهوم چیست؟

ModuShop یک **Modular Monolith** آموزشی است: یک Process / یک Deployable واحد (`ModuShop.Api`) که داخل آن چند ماژول کسب‌وکار با مرزهای سخت، Schema جدا، و قراردادهای ارتباطی صریح زندگی می‌کنند. هدف، شبیه‌سازی نظم Microservice بدون هزینهٔ شبکه و عملیات توزیع‌شده است.

## چرا لازم است؟

یادگیرنده باید ببیند چطور می‌توان:
- Domain پیچیده (Multi-Vendor E-commerce) را ماژول‌بندی کرد؛
- بدون 2PC و بدون Kafka داخلی، Consistency و Workflow را مدیریت کرد؛
- بعداً ماژول را استخراج کرد بدون بازنویسی کامل Domain.

## چه مشکلی را حل می‌کند؟

- «Monolith درهم» که همه چیز به یک DbContext و یک جدول مشترک وابسته است.
- «Microservice زودرس» که برای تیم کوچک و محیط آموزشی هزینهٔ Deploy/Observability دارد.

## چگونه در ModuShop پیاده شده؟

```mermaid
flowchart TB
  UI[frontend/modushop-web]
  API[ModuShop.Api]
  Boot[ModuShop.Bootstrapper]
  BB[BuildingBlocks]
  subgraph Modules
    Id[Identity]
    Cat[Catalog]
    Inv[Inventory]
    Ord[Order]
    Pay[Payment]
    More[...]
  end
  SQL[(SQL Server schemas)]
  UI --> API
  API --> Boot
  Boot --> Modules
  Modules --> BB
  Modules --> SQL
```

| لایه | نقش | مسیر نمونه |
| --- | --- | --- |
| Host | ترکیب ماژول‌ها، Auth، Hangfire، Health | `src/Host/ModuShop.Api/Program.cs`, `src/Host/ModuShop.Bootstrapper/ModuleRegistration.cs` |
| BuildingBlocks | AggregateRoot، CQRS، Outbox/Inbox، Contracts | `src/BuildingBlocks/*` |
| Modules | Domain/Application/Infrastructure/Presentation | `src/Modules/Order/...` و بقیه |
| Tests | Unit / Architecture / Integration / E2E | `tests/*` |

قوانین کلیدی (جزئیات در اسناد بعدی):
1. Presentation → Application → Domain؛ Infrastructure پیاده‌سازی می‌کند.
2. ارتباط sync فقط از طریق `BuildingBlocks.Contracts.ModuleApis` (مثل `IInventoryModuleApi`).
3. ارتباط async از طریق Integration Event + `OutboxMessage` / `InboxMessage`.
4. هر ماژول Schema خودش را دارد (مثلاً `order`, `inventory`, `payment`).
5. Foreign Key بین Schemaها ممنوع است.

## فایل‌های پیاده‌سازی

- `ModuleRegistration.cs` — ثبت ۱۸ ماژول + Hangfire + `OutboxDispatcher`
- `DatabaseInitializer.cs` — آماده‌سازی DB در Startup
- `ModuleDbContextBase` — Schema + Outbox/Inbox + انتشار Domain Event
- `CheckoutProcessManager` — هماهنگی Checkout
- `IdentitySeeder` — نقش‌های اولیه

## جایگزین‌ها

| گزینه | توضیح |
| --- | --- |
| Classic Monolith | سریع‌تر شروع می‌شود؛ مرزها به‌سرعت محو می‌شوند |
| Microservices از روز اول | استقلال Deploy؛ پیچیدگی شبکه، Consistency، Observability |
| Modular Monolith (انتخاب ما) | یک Deployable + مرزهای enforceable با Architecture Tests |

## Trade-offها

- **مثبت:** Deploy ساده، تراکنش محلی قوی، قراردادهای صریح، مسیر استخراج تدریجی.
- **منفی:** مقیاس‌پذیری مستقل per-module محدود؛ خطر نشت وابستگی اگر تست معماری نباشد؛ Outbox lag به‌جای پیام فوری.

## اشتباهات رایج

- ارجاع مستقیم به `*.Infrastructure` ماژول دیگر.
- اشتراک جدول/FK بین Schemaها «برای راحتی».
- قرار دادن منطق کسب‌وکار در Endpointها به‌جای Command Handler / Aggregate.
- استفاده از Domain Event به‌عنوان قرارداد بین‌ماژولی.

## تفاوت با Microservices

در Microservice هر ماژول Process و Deploy جدا دارد، ارتباط شبکه است، و Consistency تقریباً همیشه eventual. در ModuShop همان مرزها **درون یک Process** enforce می‌شوند؛ Module API فراخوانی in-process است و Outbox بدون Broker خارجی کار می‌کند (`OutboxDispatcher` + Hangfire).
