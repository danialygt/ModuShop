# وضعیت پروژه ModuShop

آخرین به‌روزرسانی: EF Migrations per-module + Outbox/Accounting integration tests (SQLite) + Document upload.

## خلاصه صادقانه

ModuShop یک Modular Monolith قابل بیلد است با Host واحد، ۱۸ ماژول لایه‌بندی‌شده، BuildingBlocks (CQRS/Outbox)، Frontend React، Docker Compose، و مستندات فارسی.

همهٔ نیازمندی‌های Definition of Done هنوز کامل نیست؛ Migrationها اضافه شده‌اند و Dev از `MigrateAsync` استفاده می‌کند، ولی E2E روی SQL واقعی هنوز وابسته به Docker است.

## ماژول‌های پیاده‌سازی‌شده (غنی / نیمه‌غنی)

| ماژول | وضعیت | نکات |
| --- | --- | --- |
| Identity | غنی | JWT، Refresh، Roles/Permissions، Seed + Migration |
| Catalog | غنی | Product/Category/Variant/Image + Demo Seed |
| Pricing | غنی | Effective dating + Money + Demo Seed |
| Inventory | غنی | Reserve/Release/Commit + RowVersion + Expire job |
| Cart | غنی | Snapshot قیمت، Expiration |
| Order | غنی | CustomerOrder + CheckoutSaga + DiscountCode |
| Payment | غنی | Idempotent callback + Simulated gateway |
| Return | غنی | State machine + ReturnSaga |
| Promotion | نیمه‌غنی | `IPromotionModuleApi` در Checkout؛ `SPRING10` |
| Shipping | نیمه‌غنی | `Shipment` + `payment.succeeded` handler |
| Notification | نیمه‌غنی | `NotificationMessage` + enqueue روی پرداخت موفق |
| Accounting | نیمه‌غنی | Double-entry + idempotency (integration test) |
| Review | نیمه‌غنی | `ProductReview` + moderation |
| Document | نیمه‌غنی | Metadata + Local/MinIO upload API |
| Audit | نیمه‌غنی | Append-only `AuditEntry` |
| Reporting | نیمه‌غنی | `DailySalesSnapshot` projection |
| Customer / Seller | نیمه‌غنی | Profile/Store |

## گردش‌های کاری

- Checkout: Cart → Reserve → Order (تخفیف اختیاری) → Payment → Confirm/Compensate
- `payment.succeeded` fan-out: Checkout + Accounting + Shipping + Notification + Audit + Reporting
- Outbox dispatcher: integration test روی SQLite (بدون Docker)
- Inventory reservation expiry: Hangfire minutely job

## تست‌ها (آخرین اجرای محلی)

- UnitTests: پاس (۴۸)
- ArchitectureTests: پاس (۸)
- IntegrationTests: Outbox + Accounting idempotency پاس (۳)؛ concurrency SQL با Docker هنوز skip می‌شود بدون Docker
- EndToEndTests: stub/compile

## محدودیت‌های شناخته‌شده

1. اجرای end-to-end واقعی نیاز به SQL Server در Docker دارد.
2. Document با Provider=Local کار می‌کند؛ MinIO وقتی سرویس بالا باشد.
3. Reporting فعلاً فقط daily sales از payment.succeeded را می‌سازد.
4. لیست سفارش‌های فرانت هنوز dem/local است نه query کامل.

## تصمیم‌های معماری کلیدی

- Modular Monolith نه Microservice
- یک SQL Server با schema جدا + Migration per-module
- ارتباط بین‌ماژولی با Module API + Integration Event/Outbox
- بدون Broker داخلی و بدون Distributed Transaction
