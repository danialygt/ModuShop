# ماژول Inventory

## مسئولیت

نگهداری موجودی کالا، Reserve/Release/Commit برای جلوگیری از Oversell، و انتشار رویدادهای مرتبط.

## Aggregate اصلی

`StockItem`

| فیلد | معنی |
| --- | --- |
| `QuantityOnHand` | موجودی فیزیکی |
| `QuantityReserved` | رزروهای فعال |
| `QuantityAvailable` | OnHand − Reserved |
| `RowVersion` | Optimistic concurrency |

## عملیات Domain

- `Reserve(quantity, reservationId, orderId)` — اگر موجودی کافی نباشد `inventory.insufficient_stock`
- `Release(reservationId)` — بازگرداندن رزرو (پرداخت ناموفق / انصراف)
- `Commit(reservationId)` — کاهش OnHand پس از پرداخت موفق
- `ExpireReservations(utcNow)` — Safety net برای TTL

Reserve برای `reservationId` تکراری **idempotent** است.

## Contract

`IInventoryModuleApi` در BuildingBlocks.Contracts:

- `ReserveAsync` / `ReleaseAsync` / `CommitAsync` / `GetStatusAsync`

## Persistence

- Schema: `inventory`
- جداول: `StockItems`, `StockReservations`, به همراه Outbox/Inbox ماژول

## تست‌ها

- Unit: قوانین oversell و reserve/release/commit
- Integration (Testcontainers.MsSql): دو رزرو همزمان روی qty=1؛ فقط یکی موفق (Skip اگر Docker نباشد)
