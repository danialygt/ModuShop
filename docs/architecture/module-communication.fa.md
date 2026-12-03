# ارتباط بین ماژول‌ها

## ۱) Synchronous Module API

برای خواندن/عملیات فوری داخل همان Request (مثلاً Reserve Inventory هنگام Checkout):

- Contract در `BuildingBlocks.Contracts.ModuleApis` (مثل `IInventoryModuleApi`)
- Implementation داخل Infrastructure همان ماژول
- مصرف‌کننده فقط به Contract وابسته است، نه به DbContext ماژول دیگر

مناسب وقتی پاسخ فوری لازم است و Consistency محلی مهم است.

## ۲) Domain Event

رویدادهای داخل یک Aggregate/ماژول:

- در همان Transaction پس از `SaveChanges` با MediatR publish می‌شوند
- Handlers داخل همان ماژول side-effect محلی انجام می‌دهند
- نباید به‌عنوان قرارداد بین ماژول‌ها استفاده شوند

## ۳) Integration Event

رویدادهای بین‌ماژولی (مثل `order.placed`, `payment.succeeded`):

- در همان Transaction کسب‌وکار داخل جدول **Outbox** ذخیره می‌شوند
- Dispatcher بعداً آن‌ها را publish می‌کند (at-least-once)
- مصرف‌کننده با **Inbox** از پردازش تکراری جلوگیری می‌کند (idempotency)

## Outbox / Inbox خلاصه

| الگو | نقش |
| --- | --- |
| Outbox | اتمیک کردن «commit دیتای ماژول + ثبت event» |
| Inbox | تضمین اینکه هر Integration Event حداکثر یک‌بار مؤثر پردازش شود |

## چه زمانی کدام؟

- **Sync API**: reserve موجودی، گرفتن قیمت فعلی، شروع پرداخت
- **Domain Event**: به‌روزرسانی read-model داخل همان ماژول
- **Integration Event**: اطلاع به Shipping / Accounting / Notification پس از موفقیت Payment
