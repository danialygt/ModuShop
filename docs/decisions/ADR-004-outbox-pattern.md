# ADR-004: Outbox Pattern

- Status: Accepted
- Date: 2026-03-12

## Context

پس از Commit باید ماژول‌های دیگر مطلع شوند. Publish مستقیم Dual Write ناامن می‌سازد.

## Decision

- Transactional Outbox با موجودیت `OutboxMessage`
- نوشتن از `ModuleDbContextBase.AddIntegrationEventAsync`
- Dispatch با `OutboxDispatcher` روی Hangfire (`ModuleRegistration`)
- Inbox با `InboxMessage` برای deduplication مصرف‌کننده

## Consequences

At-least-once delivery + امکان exactly-once effect؛ نیاز به مانیتور lag و Handler idempotent.

## Alternatives

2PC، dual write خام، CDC — رد یا خارج از محدودهٔ آموزشی فعلی.

## Related

ادغام محتوای ADR قبلی `002-outbox-inbox.fa.md`.
