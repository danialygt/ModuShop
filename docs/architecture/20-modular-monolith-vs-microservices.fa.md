# ۲۰ — Modular Monolith در برابر Microservices

## مفهوم چیست؟

مقایسهٔ دو سبک استقرار و مرزبندی: نظم ماژولار داخل یک Process در برابر سرویس‌های مستقل شبکه‌ای.

## چرا لازم است؟

تا یادگیرنده بداند ModuShop **عمداً** Microservice نیست، ولی مسیر استخراج را باز می‌گذارد.

## چه مشکلی را حل می‌کند؟

سردرگمی «چون Module داریم پس Microservice داریم» و فشار برای Kafka/K8s زودرس.

## چگونه در ModuShop پیاده شده؟

| موضوع | Modular Monolith (حال) | Microservice (آیندهٔ فرضی) |
| --- | --- | --- |
| Deploy | یک `ModuShop.Api` | سرویس per module یا per group |
| Sync call | `IInventoryModuleApi` in-process | HTTP/gRPC client |
| Async | Outbox جدول + Hangfire | Outbox + Broker |
| DB | یک SQL Server، schema جدا | Database/instance جدا |
| Tx | محلی + Saga | همان + latency/failure بیشتر |
| Boundary enforce | Project refs + Architecture tests | شبکه + قراردادهای منتشرشده |
| مثال استخراج | جدا کردن `Payment` با حفظ `PaymentSucceededIntegrationEvent` | |

کلاس‌هایی که استخراج را آسان می‌کنند:
- Contracts در `BuildingBlocks.Contracts` (نه Entityهای Domain)
- `CheckoutProcessManager` وابسته به Interface نه DbContext
- `OutboxMessage.Type` پایدار مثل `payment.succeeded`

```mermaid
flowchart TB
  subgraph Now
    H[Host] --> M1[Order]
    H --> M2[Payment]
    M1 -->|interface| M2
  end
  subgraph Later
    O[Order Service] -->|HTTP/Event| P[Payment Service]
  end
  Now -.->|extract| Later
```

## فایل‌های پیاده‌سازی مرجع

- کل ساختار `src/Modules/*`
- `BuildingBlocks.Contracts`
- `ModuleBoundaryTests`
- ADR-001 و این سند

## جایگزین‌ها

- ماندن Monolith کلاسیک
- استخراج زودرس Payment/Inventory
- Modular Monolith دائمی برای تیم کوچک — اغلب انتخاب درست

## Trade-offها

Microservice استقلال مقیاس و تیم می‌دهد؛ هزینهٔ Complexity، Debugging، و Versioning می‌گیرد. Modular Monolith نقطهٔ شروع صحیح برای بیشتر محصولات است.

## اشتباهات رایج

- کپی‌کردن Entity بین سرویس‌ها بعد از استخراج
- حفظ Join SQL بین‌سرویسی
- استخراج بدون قرارداد Event پایدار

## تفاوت با Microservices

خود این سند همان تفاوت است: ModuShop تمرین مرز و Consistency است، نه شبیه‌سازی عملیات توزیع‌شده کامل.
