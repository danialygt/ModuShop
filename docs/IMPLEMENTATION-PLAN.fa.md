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
- CheckoutProcessManager + DiscountCode از Promotion
- Demo seed کاتالوگ/قیمت/موجودی/`SPRING10`

باقیماندهٔ Phase 2:
- Migration رسمی به‌جای EnsureCreated برای همه schemaها
- همراستایی کامل UX فرانت با auth/cart persistence

### Phase 3 — Advanced Architecture (عمدتاً انجام‌شده در کد)
- Outbox در `ModuleDbContextBase`
- Inbox table
- Saga Checkout و Return
- Optimistic concurrency در Inventory
- Hangfire: Outbox dispatcher + `ExpireReservationsJob`
- `payment.succeeded` fan-out: Checkout, Accounting, Shipping, Notification, Audit, Reporting

باقیمانده:
- Integration testهای Outbox/Inbox/Saga recovery روی SQL واقعی

### Phase 4 — ماژول‌های باقی‌مانده (نیمه‌غنی)
همهٔ ۱۸ ماژول حداقل دامنهٔ واقعی دارند:
- Shipping / Notification / Accounting / Promotion / Review / Document / Audit / Reporting / Customer / Seller

### Phase 5 — Frontend (دمو هم‌راستا با API)
`frontend/modushop-web`: checkout با `cartId/customerId/discountCode`، reporting daily sales در ادمین.

### Phase 6 — مستندات و اعتبارسنجی
- docs فارسی Master Prompt + `PROJECT-STATUS.fa.md`
- Docker Compose موجود؛ E2E کامل وابسته به SQL/Docker

## قوانین کاری جاری

1. مرز ماژول شکسته نشود.
2. Application به Infrastructure وابسته نشود.
3. بعد از هر فاز معنادار: `dotnet build` و تست‌های مرتبط.
4. شبیه‌ساز درگاه پرداخت صریحاً Simulated علامت بخورد.
5. وضعیت صادقانه در `PROJECT-STATUS.fa.md` به‌روز شود.

## اولویت بعدی

1. EF Migrations per-module
2. Integration tests روی SQL (Testcontainers) برای Outbox/Idempotency
3. MinIO upload واقعی برای Document
