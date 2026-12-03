# نمای ماژول‌ها

هر ماژول مالک Domain / Application / Infrastructure / Presentation و schema جدا است.

| ماژول | Schema | قرارداد اصلی |
| --- | --- | --- |
| Identity | identity | JWT / Refresh / Roles |
| Customer | customer | CustomerProfile + Address |
| Seller | seller | SellerStore + Approve |
| Catalog | catalog | Product + Search |
| Pricing | pricing | ProductPrice + Money |
| Promotion | promotion | Code + UsageLimit |
| Inventory | inventory | Reserve/Release/Commit |
| Cart | cart | ShoppingCart snapshot |
| Order | order | CheckoutSaga + SellerGroups |
| Payment | payment | Simulated gateway + Idempotency |
| Shipping | shipping | Shipment |
| Review | review | Verified purchase |
| Return | returning | ReturnRequest + ReturnSaga |
| Accounting | accounting | JournalEntry |
| Notification | notification | NotificationMessage |
| Document | document | Local/MinIO storage |
| Audit | audit | AuditEntry |
| Reporting | reporting | DailySalesSnapshot |
