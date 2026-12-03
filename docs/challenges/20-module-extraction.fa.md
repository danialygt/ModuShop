# چالش 20: استخراج ماژول به Microservice

## آزمایش طراحی (بدون اجرای Microservice در src)
فرض کنید Payment جدا می‌شود:
- `IPaymentModuleApi` → HTTP client
- `payment.succeeded` روی Broker
- DB schema `payment` → database جدا
- `CheckoutProcessManager` بدون تغییر Intent باقی می‌ماند

عمداً در این repo سرویس جدا Deploy نکنید؛ فقط سند و چالش.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
