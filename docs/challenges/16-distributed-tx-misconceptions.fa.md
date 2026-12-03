# چالش 16: باورهای غلط تراکنش توزیع‌شده

## ساده‌لوحانه
`TransactionScope` دور `IInventoryModuleApi` + `OrderDbContext`.

## چرا بد است؟
2PC پنهان، coupling، خلاف ADR تراکنش. درست: Saga محلی.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
