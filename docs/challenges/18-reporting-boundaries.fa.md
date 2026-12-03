# چالش 18: گزارش‌گیری بدون شکستن مرز

## ساده‌لوحانه
Reporting به همه DbContextها Join بزند.

## درست
مصرف Integration Eventها و ساخت read model داخل schema `reporting` (ماژول Reporting).


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
