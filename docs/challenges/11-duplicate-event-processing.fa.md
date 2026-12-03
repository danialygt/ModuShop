# چالش 11: پردازش تکراری Event

## صورت‌مسئله
Dispatcher پیام را دوبار می‌دهد و Order دوبار Confirm/Commit می‌کند.

## درست
Inbox + guards در `CheckoutProcessManager` و `PaymentTransaction.ApplyCallback`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
