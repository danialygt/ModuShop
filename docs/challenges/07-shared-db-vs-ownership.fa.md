# چالش 07: Shared database در برابر Shared ownership

## صورت‌مسئله
یک SQL Server داریم ⇒ پس جدول مشترک و FK بین‌ماژولی OK است.

## درست
اشتراک Instance مجاز است؛ اشتراک Ownership نه. Schema جدا + بدون FK (`ModuleDbContextBase`).


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
