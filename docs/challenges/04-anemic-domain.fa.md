# چالش 04: Anemic Domain Model

## صورت‌مسئله
`StockItem` فقط property عمومی دارد و Reserve در Service procedural است.

## درست
منطق در `StockItem.Reserve/Release/Commit` با `DomainException`.

## تست
`StockItemTests`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
