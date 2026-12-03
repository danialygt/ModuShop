# برنامهٔ پیاده‌سازی ModuShop

این سند نقشهٔ کار بر اساس Master Prompt است و با وضعیت واقعی مخزن هم‌خوان نگه داشته می‌شود.

## هدف آموزشی

یادگیری Modular Monolith واقعی در .NET: مرز ماژول، مالکیت دیتابیس، CQRS، Domain/Integration Event، Outbox/Inbox، Saga، Idempotency و Consistency.

## فازها

### Phase 0 — معماری و برنامه‌ریزی (انجام‌شده)
- ساختار Solution و Module isolation
- BuildingBlocks و Contracts
- ADRهای اولیه و مستندات پایه

### Phase 1 — Foundation (انجام‌شده)
- Host + Bootstrapper
- MediatR / FluentValidation / Serilog / Scalar / Hangfire
- Architecture tests مبتنی بر reflection
- Health endpoint

### Phase 2 — Vertical Slice خرید (عمدتاً انجام‌شده)
ماژول‌های غنی:
- Identity (JWT + Refresh + Roles/Permissions)
- Catalog / Pricing / Inventory / Cart / Order / Payment

گردش CheckoutProcessManager پیاده شده است.

باقیماندهٔ Phase 2:
- Customer profile واقعی (فعلاً اسکلت/Root نازک)
- Migration رسمی به‌جای EnsureCreated برای همه schemaها
- Seed کامل محصولات/موجودی برای دمو

### Phase 3 — Advanced Architecture (عمدتاً انجام‌شده در کد)
- Outbox در `ModuleDbContextBase`
- Inbox table
- Saga Checkout و Return
- Optimistic concurrency در Inventory

باقیمانده:
- Integration testهای Outbox/Inbox/Saga recovery روی SQL واقعی
- Expiration job برای Reservation

### Phase 4 — ماژول‌های باقی‌مانده (ناقص)
غنی‌سازی در جریان:
- Seller, Customer, Shipping, Notification, Accounting

نازک/اسکلت:
- Promotion (قواعد دامنه دارد اما جریان کامل Checkout تخفیف ناقص است)
- Review, Document, Audit, Reporting

### Phase 5 — Frontend (انجام‌شده برای دمو)
`frontend/modushop-web` با صفحات اصلی و build موفق.

### Phase 6 — مستندات و اعتبارسنجی (عمدتاً انجام‌شده برای docs)
- مجموعهٔ docs طبق Master Prompt: architecture 01–20، ADRها، workflows، tutorials، challenges
- `PROJECT-STATUS.fa.md` و ایندکس `docs/README.fa.md`
- Docker Compose موجود؛ اجرای کامل وابسته به Docker/SQL در محیط

## قوانین کاری جاری

1. مرز ماژول شکسته نشود.
2. Application به Infrastructure وابسته نشود.
3. بعد از هر فاز معنادار: `dotnet build` و تست‌های مرتبط.
4. شبیه‌ساز درگاه پرداخت صریحاً Simulated علامت بخورد.
5. وضعیت صادقانه در `PROJECT-STATUS.fa.md` به‌روز شود.

## اولویت بعدی (ترتیب)

1. Database initializer برای همه DbContextها + seed کاربران دمو
2. غنی‌سازی Customer / Seller / Shipping / Notification / Accounting
3. تکمیل مجموعهٔ مستندات فارسی + Mermaid
4. Integration tests برای Idempotency / Outbox / Concurrency وقتی Docker در دسترس است
