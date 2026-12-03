# وضعیت پروژه ModuShop

آخرین به‌روزرسانی: Redeem پروموشن، Refund accounting، Seller ownership API، Redis cache اختیاری، تست‌های Authorization.

## خلاصه صادقانه

Modular Monolith آموزشی قابل بیلد. checkout/payment/outbox/inbox و isolation فروشنده/مشتری در کد پوشش داده شده‌اند. محیط فعلی بدون Docker است؛ concurrency SQL و E2E HTTP واقعی هنوز اینجا اجرا نمی‌شود.

## چک‌لیست Definition of Done

- [x] Solution builds successfully
- [x] Every module owns DbContext + schema + migrations
- [x] Cross-module dependency rules tested
- [x] Checkout + payment simulation
- [x] Idempotency / Outbox / Inbox tested (SQLite)
- [x] Saga compensation + partial return tested
- [x] Accounting payment + refund posting
- [x] Authorization isolation tested (customer/seller)
- [x] Promotion quote + redeem after payment
- [x] Catalog search + optional Redis/memory cache
- [x] Persian docs + ADRs + challenges
- [x] Docker Compose / Dockerfile / .env.example
- [ ] Live SQL/API/Frontend در این محیط (نیاز Docker)
- [ ] InventoryConcurrency Testcontainers run
- [ ] Full HTTP E2E روی SQL واقعی

## تست‌ها

- UnitTests: ۵۶ پاس (شامل OrderAuthorization)
- ArchitectureTests: ۸ پاس
- IntegrationTests بدون Docker: ۴ پاس
- InventoryConcurrency: DockerFact

## محدودیت‌ها

1. بدون Docker در این محیط.
2. `Redis:Enabled=false` پیش‌فرض؛ Memory cache همیشه فعال است.
3. Document با Local storage؛ MinIO با `DocumentStorage:Provider=Minio`.
