# آموزش: افزودن Query جدید

## هدف

خواندن داده بدون تغییر State.

## مراحل (نمونه: `GetOrderQuery` / `GetStockQuery`)

1. پوشه `*.Application/Queries/YourQuery/`.
2. `YourQuery : IQuery<YourDto?>`.
3. Handler فقط می‌خواند؛ بهتر است از طریق abstraction ماژول (`IOrderReadStore` یا Repository) نه منطق نوشتن.
4. DTO را در Application تعریف کنید؛ Entity دامنه را از Presentation برنگردانید.
5. Endpoint GET → `Send(query)`.

## نکات

- Query نباید Reservation/Payment ایجاد کند.
- برای دادهٔ ماژول دیگر: Module API یا read model تغذیه شده از Integration Event — نه Join schema خارجی.
