# ADR-001: Modular Monolith

- Status: Accepted
- Date: 2026-03-12

## Context

نیاز به مرجع آموزشی Multi-Vendor E-commerce با ماژول‌های متعدد داریم. تیم کوچک است و هزینهٔ عملیاتی Microservice برای شروع بالاست، اما مرزها باید از روز اول درست باشند.

## Decision

معماری **Modular Monolith** انتخاب شد: یک Solution / یک Host (`ModuShop.Api` + `ModuShop.Bootstrapper`)، ماژول‌های جدا با Schema جدا، ارتباط فقط از طریق `BuildingBlocks.Contracts`.

## Consequences

### مثبت
- Deploy ساده آموزشی
- تراکنش محلی قوی داخل هر ماژول
- مسیر استخراج تدریجی با حفظ Aggregateهایی مثل `CustomerOrder`, `StockItem`, `PaymentTransaction`

### منفی
- خطر نشت وابستگی بدون Architecture Tests
- مقیاس مستقل per-module محدودتر از Microservice

## Compliance

`ModuleBoundaryTests` و ساختار `src/Modules/*`.

## Alternatives

Classic monolith، microservices از روز اول.
