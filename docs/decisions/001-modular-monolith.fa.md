# ADR 001: Modular Monolith

- Status: Accepted
- Date: 2026-03-12

## Context

نیاز به یک سیستم e-commerce آموزشی با ماژول‌های متعدد (Catalog، Inventory، Order، Payment، …) داریم. تیم کوچک است و هزینهٔ عملیاتی Microservice (network, deploy, observability) برای شروع بالا است، اما می‌خواهیم مرزها از روز اول درست باشند.

## Decision

معماری **Modular Monolith** را انتخاب می‌کنیم:

- یک Solution / یک Host API
- ماژول‌های جدا با Schema جدا
- ارتباط فقط از طریق Contracts (Module API + Integration Events)

## Consequences

### مثبت
- Deploy ساده برای محیط آموزشی
- تراکنش محلی قوی داخل هر ماژول
- امکان استخراج تدریجی ماژول به سرویس مستقل

### منفی
- خطر نشت وابستگی بین ماژول‌ها اگر Architecture Tests نباشد
- مقیاس‌پذیری مستقل per-module محدودتر از Microservice

## Compliance

Architecture Tests با ArchUnitNET این قوانین را enforce می‌کنند.
