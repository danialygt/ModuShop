# آموزش: افزودن Integration Event

## هدف

قرارداد پایدار بین ماژول‌ها.

## مراحل

1. Record جدید در `BuildingBlocks.Contracts/IntegrationEvents/` ارث‌بر از `IntegrationEventBase`.
2. `EventType` رشته‌ای پایدار (مثل `payment.succeeded`).
3. در ماژول تولیدکننده، پس از تصمیم کسب‌وکار: `AddIntegrationEventAsync` + `SaveChangesAsync`.
4. Handler مصرف‌کننده: کلاس مشتق از `IntegrationEventHandlerBase<T>` (الگو: `PaymentSucceededCheckoutHandler`).
5. ثبت Handler در DI ماژول مصرف‌کننده.
6. Idempotency با Inbox / guards دامنه.
7. Version را در صورت breaking change افزایش دهید.

## تست پیشنهادی

تکرار Dispatch همان پیام نباید side-effect دوم بسازد.
