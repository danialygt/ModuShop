# چالش 13: Inbox Deduplication

## صورت‌مسئله
Handler بدون ثبت Inbox هر بار ایمیل/سند حسابداری می‌سازد.

## درست
`InboxMessages` با ایندکس یکتا `(Id, Consumer)` در `ModuleDbContextBase`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
