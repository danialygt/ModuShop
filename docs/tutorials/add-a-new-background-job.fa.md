# آموزش: افزودن Background Job

## هدف

کار دوره‌ای یا تأخیردار با Hangfire — مثل `OutboxDispatcher`.

## مراحل

1. سرویس Scoped/Transient با متد عمومی قابل فراخوانی Hangfire بنویسید.
2. در `ModuleRegistration` (یا DI ماژول) ثبت کنید.
3. `RecurringJob.AddOrUpdate<YourJob>(...)` شبیه ثبت Dispatcher.
4. برای کار روی DbContext ماژول، از `ModuleDbContextAccessor` یا scope جدید استفاده کنید — نه DbContext captive.
5. `[AutomaticRetry]` را آگاهانه تنظیم کنید.
6. Dashboard: `/hangfire`.

## مثال‌های خوب آموزشی

- Outbox dispatch (موجود)
- انقضای Reservationهای `StockItem.ExpireReservations`
- پاکسازی Cart منقضی
