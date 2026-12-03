# چالش 10: از دست رفتن Event در حافظه

## صورت‌مسئله
Publish MediatR قبل از SaveChanges یا فقط in-memory بدون Outbox برای Crossing.

## چرا بد است؟
Crash ⇒ ناسازگاری. برای Integration از `OutboxMessage` استفاده کنید.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
