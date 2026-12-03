# وضعیت پروژه ModuShop

آخرین به‌روزرسانی: ادامهٔ پیاده‌سازی Master Prompt — fan-out پرداخت + Audit/Reporting projections.

## خلاصه صادقانه

ModuShop یک Modular Monolith قابل بیلد است با Host واحد، ۱۸ ماژول لایه‌بندی‌شده، BuildingBlocks (CQRS/Outbox)، Frontend React، Docker Compose، و مستندات فارسی.

همهٔ نیازمندی‌های Definition of Done هنوز کامل نیست؛ تمرکز روی correctness معماری و vertical slice خرید بوده است.

## ماژول‌های پیاده‌سازی‌شده (غنی / نیمه‌غنی)

| ماژول | وضعیت | نکات |
| --- | --- | --- |
| Identity | غنی | JWT، Refresh، Roles/Permissions، Seed |
| Catalog | غنی | Product/Category/Variant/Image + Demo Seed |
| Pricing | غنی | Effective dating + Money + Demo Seed |
| Inventory | غنی | Reserve/Release/Commit + RowVersion + Demo Seed |
| Cart | غنی | Snapshot قیمت، Expiration |
| Order | غنی | CustomerOrder + SellerOrderGroup + CheckoutSaga + DiscountCode |
| Payment | غنی | Idempotent callback + Simulated gateway |
| Return | غنی | State machine + ReturnSaga |
| Promotion | نیمه‌غنی | `IPromotionModuleApi` در Checkout؛ کد نمونه `SPRING10` |
| Shipping | نیمه‌غنی | `Shipment` + `payment.succeeded` handler |
| Notification | نیمه‌غنی | `NotificationMessage` + enqueue روی پرداخت موفق |
| Accounting | نیمه‌غنی | Double-entry `JournalEntry` + idempotency key |
| Review | نیمه‌غنی | `ProductReview` + moderation via Module API |
| Document | نیمه‌غنی | `StoredDocument` metadata (MinIO key) |
| Audit | نیمه‌غنی | Append-only `AuditEntry` + payment.succeeded handler |
| Reporting | نیمه‌غنی | `DailySalesSnapshot` projection (بدون ownership سفارش) |
| Customer / Seller | نیمه‌غنی | Profile/Store |

## ماژول‌های ناقص / اسکلت

تقریباً همهٔ ۱۸ ماژول حداقل یک دامنهٔ واقعی دارند؛ عمق آموزشی و Migration/E2E هنوز فاصله با DoD دارد.

## گردش‌های کاری

- Checkout: Cart → Reserve → Order (با تخفیف اختیاری) → Payment → Confirm/Compensate
- `payment.succeeded` fan-out: Checkout + Accounting + Shipping + Notification + Audit + Reporting
- Payment duplicate callback: Domain + Unit Test
- Inventory oversell: Unit Test؛ Integration بدون Docker skip می‌شود

## تست‌ها (آخرین اجرای محلی)

- UnitTests: پاس (۴۸)
- Hangfire job: `inventory-expire-reservations`
- ArchitectureTests: پاس (۸)
- IntegrationTests: concurrency موجود؛ بدون Docker skip
- EndToEndTests: stub/compile

## محدودیت‌های شناخته‌شده

1. Migration رسمی EF برای همه schemaها هنوز تولید/اعمال خودکار نشده؛ Dev از EnsureCreated/initializer استفاده می‌کند.
2. اجرای end-to-end واقعی نیاز به SQL Server در Docker دارد.
3. Upload واقعی به MinIO برای Document هنوز mock/metadata است.
4. Reporting فعلاً فقط daily sales از payment.succeeded را می‌سازد.

## تصمیم‌های معماری کلیدی

- Modular Monolith نه Microservice
- یک SQL Server با schema جدا
- ارتباط بین‌ماژولی با Module API + Integration Event/Outbox
- بدون Broker داخلی و بدون Distributed Transaction

## تمرین‌های پیشنهادی بعدی برای یادگیرنده

1. اضافه کردن Migration per-module و حذف EnsureCreated
2. Integration Test برای Outbox dispatcher crash
3. تکمیل Audit trail برای تغییرات Order/Payment
4. استخراج فرضی Catalog به سرویس جدا (فقط طراحی)
5. اتصال واقعی MinIO برای Document upload
