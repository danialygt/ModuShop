# وضعیت پروژه ModuShop

آخرین به‌روزرسانی: ادامهٔ پیاده‌سازی Master Prompt — Shipping/Notification/Accounting/Promotion/Review/Document + Demo Seed.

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
| Customer / Seller | نیمه‌غنی | Profile/Store |

## ماژول‌های ناقص / اسکلت

Audit، Reporting — ساختار دارند؛ Reporting بدون شکستن ownership کامل نشده.

## گردش‌های کاری

- Checkout: Cart → Reserve → Order (با تخفیف اختیاری) → Payment → Confirm/Compensate
- `payment.succeeded` fan-out: Checkout confirm + Accounting + Shipping + Notification (Outbox handlers)
- Payment duplicate callback: Domain + Unit Test
- Inventory oversell: Unit Test؛ Integration بدون Docker skip می‌شود

## تست‌ها (آخرین اجرای محلی)

- UnitTests: پاس (۴۰+)
- ArchitectureTests: پاس (۸)
- IntegrationTests: concurrency موجود؛ بدون Docker skip
- EndToEndTests: stub/compile

## محدودیت‌های شناخته‌شده

1. Migration رسمی EF برای همه schemaها هنوز تولید/اعمال خودکار نشده؛ Dev از EnsureCreated/initializer استفاده می‌کند.
2. Reporting بدون شکستن ownership کامل نشده.
3. اجرای end-to-end واقعی نیاز به SQL Server در Docker دارد.
4. Upload واقعی به MinIO برای Document هنوز mock/metadata است.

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
