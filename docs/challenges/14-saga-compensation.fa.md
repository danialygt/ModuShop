# چالش 14: Saga و Compensation

## آزمایش
پس از Reserve موفق، Initiate Payment را fail کنید و ببینید `CompensateReservationsAsync` صدا زده می‌شود.

## مرجع
`CheckoutProcessManager`, `CheckoutSaga`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
