# چالش 06: زیاده‌روی CQRS

## صورت‌مسئله
برای هر CRUD بی‌قانون، شش کلاس Command/Query بدون Invariant.

## درست
CQRS جایی که Write/Read و Validation واقعی جدا می‌شوند (`StartCheckout`, Payments). برای اسکلت‌های ساده، از Over-engineering پرهیز کنید ولی الگوی پروژه را بشکنید فقط با آگاهی.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
