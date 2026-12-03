# وضعیت پروژه ModuShop

آخرین به‌روزرسانی: هم‌زمان با ادامهٔ پیاده‌سازی بر اساس Master Prompt کامل.

## خلاصه صادقانه

ModuShop یک Modular Monolith قابل بیلد است با Host واحد، ۱۸ ماژول لایه‌بندی‌شده، BuildingBlocks (CQRS/Outbox)، Frontend React، Docker Compose، و مستندات فارسی اولیه.

همهٔ نیازمندی‌های Definition of Done هنوز کامل نیست؛ تمرکز روی correctness معماری و vertical slice خرید بوده است.

## ماژول‌های پیاده‌سازی‌شده (غنی)

| ماژول | وضعیت | نکات |
| --- | --- | --- |
| Identity | غنی | JWT، Refresh، Roles/Permissions، Seed |
| Catalog | غنی | Product/Category/Variant/Image |
| Pricing | غنی | Effective dating + Money |
| Inventory | غنی | Reserve/Release/Commit + RowVersion |
| Cart | غنی | Snapshot قیمت، Expiration |
| Order | غنی | CustomerOrder + SellerOrderGroup + CheckoutSaga |
| Payment | غنی | Idempotent callback + Simulated gateway |
| Return | غنی | State machine + ReturnSaga |
| Promotion | نیمه‌غنی | قواعد تخفیف دامنه؛ اتصال کامل Checkout ناقص |

## ماژول‌های ناقص / اسکلت

Customer، Seller، Shipping، Review، Accounting، Notification، Document، Audit، Reporting — ساختار کامل دارند ولی بسیاری هنوز حول Root/اسکلت اولیه هستند.

## گردش‌های کاری

- Checkout (کد): Cart → Reserve → Order → Payment → Confirm/Compensate
- Payment duplicate callback: در Domain پوشش داده شده و Unit Test دارد
- Inventory oversell: Unit Test دارد؛ Integration Testcontainers در نبود Docker skip می‌شود
- Return/Refund saga: کد موجود؛ تست E2E کامل نشده

## تست‌ها (آخرین اجرای محلی)

- UnitTests: پاس (حدود ۳۱)
- ArchitectureTests: پاس (مرز ماژول با reflection)
- IntegrationTests: کد concurrency موجود؛ بدون Docker اجرا نمی‌شود
- EndToEndTests: stub/compile

## محدودیت‌های شناخته‌شده

1. Migration رسمی EF برای همه schemaها هنوز تولید/اعمال خودکار نشده؛ Identity از `EnsureCreated` استفاده می‌کند.
2. مجموعهٔ مستندات Master Prompt (architecture 01–20، ADR-001..008، workflows، tutorials، challenges) ایجاد شده است؛ کیفیت آموزشی را می‌توان با مثال‌های اجرایی بیشتر غنی کرد.
3. پوشهٔ `docs/challenges` با ۲۰ آزمایش آموزشی ایجاد شده است (فقط در docs؛ نه در src).
4. Reporting بدون شکستن ownership کامل نشده.
5. اجرای end-to-end واقعی نیاز به SQL Server در Docker دارد.

## تصمیم‌های معماری کلیدی

- Modular Monolith نه Microservice
- یک SQL Server با schema جدا
- ارتباط بین‌ماژولی با Module API + Integration Event/Outbox
- بدون Broker داخلی
- بدون Distributed Transaction

## تمرین‌های پیشنهادی بعدی برای یادگیرنده

1. اضافه کردن Migration per-module و حذف EnsureCreated
2. نوشتن Integration Test برای Outbox dispatcher crash
3. اتصال Promotion به Checkout
4. استخراج فرضی Catalog به سرویس جدا (فقط طراحی)
5. تکمیل Accounting double-entry برای PaymentSucceeded
