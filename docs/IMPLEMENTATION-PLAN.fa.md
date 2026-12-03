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
- همراستایی کامل‌تر UX فرانت با persistence واقعی سفارش‌ها

### Phase 3 — Advanced Architecture (عمدتاً انجام‌شده در کد)
- Outbox در `ModuleDbContextBase`
- Inbox table
- Saga Checkout و Return
- Optimistic concurrency در Inventory
- Hangfire: Outbox dispatcher + `ExpireReservationsJob`
- `payment.succeeded` fan-out: Checkout, Accounting, Shipping, Notification, Audit, Reporting
- Integration tests: Outbox dispatch + Accounting idempotency (SQLite، بدون Docker)

باقیمانده:
- Integration test concurrency/saga recovery روی SQL واقعی (Testcontainers) وقتی Docker در دسترس است

### Phase 4 — ماژول‌های باقی‌مانده (نیمه‌غنی)
همهٔ ۱۸ ماژول دامنهٔ واقعی + `InitialCreate` migration دارند.
Document: Local storage پیش‌فرض + MinIO اختیاری + `/api/documents/upload`.

### Phase 5 — Frontend (دمو هم‌راستا با API)
`frontend/modushop-web`: checkout با `cartId/customerId/discountCode`، reporting daily sales در ادمین.

### Phase 6 — مستندات و اعتبارسنجی
- docs فارسی + `migrations.fa.md`
- Docker Compose موجود؛ E2E کامل وابسته به SQL/Docker

## قوانین کاری جاری

1. مرز ماژول شکسته نشود.
2. Application به Infrastructure وابسته نشود.
3. بعد از هر فاز معنادار: `dotnet build` و تست‌های مرتبط.
4. شبیه‌ساز درگاه پرداخت صریحاً Simulated علامت بخورد.
5. وضعیت صادقانه در `PROJECT-STATUS.fa.md` به‌روز شود.

## اولویت بعدی

1. E2E روی Docker Compose (SQL + API + frontend)
2. لیست سفارش‌های واقعی در فرانت
3. Inbox consumer idempotency test روی SQL
