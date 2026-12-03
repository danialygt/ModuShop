# ۱۱ — Outbox / Inbox

## مفهوم چیست؟

**Transactional Outbox:** Integration Event در همان Transaction کسب‌وکار در جدول `OutboxMessages` نوشته می‌شود؛ بعداً Dispatcher آن را تحویل می‌دهد.

**Inbox:** مصرف‌کننده قبل از اعمال side-effect، شناسهٔ پیام را در `InboxMessages` ثبت می‌کند تا پردازش تکراری اثر تکراری نسازد.

## چرا لازم است؟

بین «Commit موفق» و «Publish» ممکن است Process کرش کند. بدون Outbox، Event گم می‌شود یا Dual Write ناسازگار می‌ماند.

## چه مشکلی را حل می‌کند؟

- Lost message بعد از Commit
- Duplicate processing در مصرف‌کننده (at-least-once delivery)

## چگونه در ModuShop پیاده شده؟

### مدل‌ها
- `OutboxMessage` — Id, Type, Content, OccurredOnUtc, ProcessedOnUtc, Error, RetryCount, Version
- `InboxMessage` — Id + Consumer (unique)

هر دو در `ModuleDbContextBase.OnModelCreating` برای Schema ماژول map می‌شوند.

### نوشتن
`AddIntegrationEventAsync` → ردیف Outbox → `SaveChangesAsync` اتمیک با Aggregate.

### خواندن / Dispatch
`OutboxDispatcher.DispatchPendingAsync` با Hangfire (`RecurringJob` در `ModuleRegistration`):
- تا ۵۰ پیام pending با RetryCount < 10
- Handlerهای `IIntegrationEventHandler` با `EventType` مطابق
- در موفقیت `ProcessedOnUtc` ست می‌شود

```mermaid
flowchart LR
  TX[Business Transaction] --> AG[Aggregate rows]
  TX --> OB[OutboxMessages]
  OB --> HF[Hangfire OutboxDispatcher]
  HF --> H[Integration Handlers]
  H --> IB[InboxMessages]
  H --> FX[Side effects]
```

## فایل‌های پیاده‌سازی

- `OutboxMessage.cs`, `InboxMessage.cs`
- `ModuleDbContextBase.cs`
- `OutboxDispatcher.cs`
- `ModuleRegistration.cs` (Hangfire + RecurringJob)
- ADR مرتبط: `docs/decisions/ADR-004-outbox-pattern.md`

## جایگزین‌ها

| الگو | وضعیت |
| --- | --- |
| Dual write بدون Outbox | رد |
| 2PC / DTC | رد |
| Change Data Capture | پیچیده برای آموزش |
| Broker transactional outbox | بعد از استخراج Microservice |

## Trade-offها

+ قابلیت اطمینان  
− Latency و نیاز به مانیتور Outbox lag / RetryCount  
− at-least-once ⇒ Handler باید idempotent باشد

## اشتباهات رایج

- Publish مستقیم از Handler بدون Outbox برای Crossing modules
- علامت Processed قبل از موفقیت همه Handlerها بدون استراتژی واضح
- Inbox بدون unique (Id, Consumer)

## تفاوت با Microservices

جدول Outbox می‌تواند به Publisher روی Kafka تبدیل شود؛ Inbox روی هر سرویس مصرف‌کننده می‌ماند. ایدهٔ اتمیک‌بودن Commit+Outbox یکسان است.
