# برنامهٔ پیاده‌سازی ModuShop

بر اساس Master Prompt کامل؛ وضعیت با مخزن هم‌خوان است.

## فازها

| فاز | وضعیت |
| --- | --- |
| 0 Architecture & Plan | انجام‌شده |
| 1 Foundation | انجام‌شده |
| 2 Vertical Slice خرید | انجام‌شده |
| 3 Outbox/Inbox/Saga/Concurrency | انجام‌شده (concurrency SQL نیازمند Docker) |
| 4 Remaining modules | انجام‌شده (نیمه‌غنی تا غنی آموزشی) |
| 5 Frontend | انجام‌شده (دمو متصل + fallback) |
| 6 Docs & Validation | انجام‌شده؛ E2E SQL واقعی در محیط بدون Docker باز است |

## باقیماندهٔ وابسته به محیط

1. بالا آوردن `docker compose` و اجرای InventoryConcurrency + HTTP E2E واقعی
2. تنظیم `DocumentStorage:Provider=Minio` وقتی MinIO در دسترس است
