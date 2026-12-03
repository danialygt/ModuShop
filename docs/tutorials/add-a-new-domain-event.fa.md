# آموزش: افزودن Domain Event

## هدف

اعلام رخداد داخل همان ماژول.

## مراحل

1. Record در `*.Domain/Events/` که `IDomainEvent` را پیاده کند (الگو: `OrderDomainEvents.cs`).
2. در متد Aggregate با `RaiseDomainEvent(...)` ثبت کنید (مثل `CustomerOrder.Place`).
3. Handler در Application/Infrastructure **همان ماژول** با MediatR.
4. به یاد داشته باشید: Publish بعد از `SaveChanges` در `ModuleDbContextBase` است؛ برای اثر بین‌ماژولی حیاتی از Integration Event + Outbox استفاده کنید.

## اشتباه رایج

Subscribe کردن ماژول دیگر به Domain Event داخلی شما.
