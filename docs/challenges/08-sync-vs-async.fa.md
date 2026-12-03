# چالش 08: Sync در برابر Async

## صورت‌مسئله
همه چیز Integration Event شود، یا همه چیز Sync API.

## درست
Reserve/Initiate در Checkout = Sync Module API؛ تکمیل پس از پرداخت = Integration Event (`payment.succeeded`). سند `08-module-communication.fa.md`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
