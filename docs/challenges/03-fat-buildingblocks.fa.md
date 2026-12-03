# چالش 03: BuildingBlocks چاق

## صورت‌مسئله
انتقال `CustomerOrder` یا قوانین Pricing به BuildingBlocks.

## چرا بد است؟
Shared Kernel سمی؛ همه ماژول‌ها به تغییرات Domain حساس می‌شوند.

## درست
BuildingBlocks فقط abstractions عمومی: `AggregateRoot`, `Money`, `ICommand`, Outbox primitives, Contracts.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
