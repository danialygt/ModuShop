# ADR 002: Outbox / Inbox

- Status: Accepted
- Date: 2026-03-12

## Context

پس از commit موفق در یک ماژول باید ماژول‌های دیگر مطلع شوند. Publish مستقیم به Bus داخل همان Request ریسک دوگانگی ایجاد می‌کند: commit موفق و publish ناموفق (یا برعکس).

## Decision

از الگوی **Transactional Outbox** برای تولید Integration Event و **Inbox** برای مصرف idempotent استفاده می‌کنیم.

1. در `SaveChanges` همان ماژول، ردیف Outbox هم نوشته می‌شود.
2. Background Dispatcher پیام‌های پردازش‌نشده را publish می‌کند.
3. مصرف‌کننده قبل از پردازش، Inbox را چک/ثبت می‌کند.

## Consequences

### مثبت
- at-least-once delivery با امکان exactly-once effect
- مقاوم در برابر Crash بین commit و publish

### منفی
- Latency بیشتر نسبت به in-process call
- نیاز به Monitoring روی Outbox lag

## Alternatives considered

- 2PC / distributed transaction — رد شد (پیچیدگی و coupling)
- Dual write بدون Outbox — رد شد (ناپایدار)
