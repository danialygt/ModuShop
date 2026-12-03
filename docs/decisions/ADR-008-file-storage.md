# ADR-008: File Storage

- Status: Accepted
- Date: 2026-03-12

## Context

Catalog/Document به ذخیرهٔ تصویر و فایل نیاز دارند. ذخیره روی دیسک محلی Host برای Docker و استخراج بعدی مناسب نیست.

## Decision

- MinIO (S3-compatible) در Docker Compose برای object storage
- ماژول `Document` مالک متادیتا و ارجاع فایل است؛ باینری در object store
- عدم Commit فایل باینری بزرگ در Git
- تنظیمات از Configuration/Options؛ بدون secret واقعی در repo

## Consequences

وابستگی زیرساختی اضافه در Dev؛ قرارداد ذخیره باید پشت Abstraction باشد تا بتوان provider را عوض کرد.

## Alternatives

فایل‌سیستم محلی، Azure Blob/S3 واقعی در cloud، ذخیره در SQL (رد برای فایل بزرگ).

## Notes

Redis فقط در صورت use-case موجه (مثلاً cache)؛ پیام‌رسانی اصلی ماژول‌ها همچنان بدون Broker خارجی است.
