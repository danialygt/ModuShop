# چالش 15: Optimistic Concurrency

## آزمایش
دو Reserve هم‌زمان روی موجودی ۱ با `InventoryConcurrencyTests`.

## مرجع
`StockItem.RowVersion`, `StockItemConfiguration`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
