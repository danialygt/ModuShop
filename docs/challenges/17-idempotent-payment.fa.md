# چالش 17: پرداخت Idempotent

## آزمایش
دو بار `ApplyCallback(true)`؛ دومی `false` برمی‌گرداند و Event تکراری نمی‌سازد.

## مرجع
`PaymentTransaction`, `PaymentTests`, IdempotencyKey در Initiate.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
