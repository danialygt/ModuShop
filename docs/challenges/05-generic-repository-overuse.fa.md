# چالش 05: زیاده‌روی Generic Repository

## صورت‌مسئله
`IRepository<T>` تنها abstraction برای همه Aggregateها بدون متدهای دامنهٔ معنایی.

## چرا بد است؟
Queryهای پیچیده نشت می‌کنند؛ Intent پنهان می‌شود.

## درست
Repositoryهای مشخص مثل `IStockItemRepository`, `IOrderRepository`, `ICheckoutSagaRepository`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
