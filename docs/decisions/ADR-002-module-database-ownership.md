# ADR-002: Module Database Ownership

- Status: Accepted
- Date: 2026-03-12

## Context

اگر همه ماژول‌ها یک مدل دادهٔ مشترک و FK بین‌ماژولی داشته باشند، مرز منطقی بی‌معنی می‌شود.

## Decision

- یک SQL Server برای محیط آموزشی
- **Schema جدا per module** از طریق `ModuleDbContextBase.Schema`
- DbContext جدا (`OrderDbContext`, `PaymentDbContext`, Identity، …)
- ممنوعیت FK بین schemaها؛ فقط تبادل شناسه (Guid)
- جداول `OutboxMessages` / `InboxMessages` داخل schema همان ماژول

## Consequences

### مثبت
- Ownership واضح؛ آمادهٔ جداسازی فیزیکی DB
- کاهش Joinهای پنهان

### منفی
- Reporting باید از Integration Event یا API خوانده شود نه Join آزاد
- مدیریت Migration چند schema

## Alternatives

Database-per-module روی instance جدا (سنگین‌تر)، shared tables (رد شد).
