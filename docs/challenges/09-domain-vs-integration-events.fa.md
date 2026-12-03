# چالش 09: Domain Event در برابر Integration Event

## صورت‌مسئله
ماژول Shipping به `OrderPlacedDomainEvent` داخل Order subscribe کند.

## درست
Domain Event داخلی؛ Crossing با `OrderPlacedIntegrationEvent` + Outbox.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
