# چالش 02: وابستگی دایره‌ای ماژول‌ها

## صورت‌مسئله
Order.Application به Catalog.Application و برعکس ارجاع می‌دهد.

## ساده‌لوحانه
ProjectReference دوطرفه برای «راحتی DTO».

## چرا بد است؟
کامپایل شکننده، چرخهٔ منطقی، عدم امکان استخراج تکی.

## درست
Contracts در `BuildingBlocks.Contracts`؛ یا Integration Event یک‌طرفه.

## تست
بررسی گراف Reference؛ منع reference متقابل Applicationها.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
