# چالش 12: Transactional Outbox

## آزمایش
عمداً Publish مستقیم بعد از Save را با مسیر `AddIntegrationEventAsync` مقایسه کنید. Crash بین آن‌ها فقط در حالت بدون Outbox Event را گم می‌کند.

## مرجع کد
`ModuleDbContextBase`, `OutboxDispatcher`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
