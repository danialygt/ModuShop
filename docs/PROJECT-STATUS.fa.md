# وضعیت پروژه ModuShop

آخرین به‌روزرسانی: تکمیل شکاف‌های Master Prompt (Inbox، Order list، Search، RateLimit، تست‌های Saga/Return، Document upload، Migrations).

## خلاصه صادقانه

ModuShop یک Modular Monolith آموزشی قابل بیلد است. vertical slice خرید و اکثر ماژول‌ها پیاده شده‌اند. محیط فعلی Cloud فاقد Docker است؛ بنابراین تست concurrency SQL و E2E واقعی HTTP روی SQL Server در این ماشین اجرا نمی‌شود، ولی کد/Testcontainers آماده است.

## چک‌لیست Definition of Done

- [x] Solution builds successfully
- [x] Every module owns DbContext + schema + migrations
- [x] Cross-module dependency rules tested (ArchitectureTests)
- [x] Checkout workflow coded (CheckoutProcessManager)
- [x] Payment simulation coded
- [x] Idempotency tested (unit + accounting integration)
- [x] Outbox processing tested (SQLite integration)
- [x] Inbox deduplication tested (SQLite integration)
- [x] Saga compensation / partial return tested (unit)
- [x] Accounting invariants tested
- [x] Authorization isolation helpers on order list endpoints
- [x] Persian architecture docs + ADRs + challenges (۲۰ مورد)
- [x] Docker Compose / Dockerfile / .env.example
- [ ] API/Frontend start against live SQL in this environment (نیاز به Docker/SQL)
- [ ] Inventory concurrency Testcontainers run (نیاز به Docker)
- [ ] Full HTTP E2E of ۷ سناریو روی SQL واقعی

## تست‌ها (آخرین اجرا)

- UnitTests: ۵۳ پاس
- ArchitectureTests: ۸ پاس
- IntegrationTests (بدون Docker): ۴ پاس (Outbox/Inbox/Accounting)
- InventoryConcurrencyTests: DockerFact (بدون Docker skip)
- EndToEndTests: کاتالوگ سناریوها + stub

## محدودیت‌ها

1. بدون Docker در این محیط، SQL واقعی بالا نمی‌آید.
2. فرانت هنوز برای برخی مسیرها fallback دمو دارد اگر API در دسترس نباشد.
3. Reporting فقط projection روزانه فروش از payment.succeeded است.
4. Seller order isolation آموزشی روی claim/userId است؛ نگاشت SellerStore.Id ↔ OwnerUserId در لایه غنی‌تر قابل گسترش است.
