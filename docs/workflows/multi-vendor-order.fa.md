# Workflow: Multi-Vendor Order

## هدف

یک سبد از چند Seller تبدیل به یک `CustomerOrder` با چند `SellerOrderGroup` شود، در حالی که Inventory per product و Payment برای کل سفارش یکپارچه است.

## مدل دامنه

`CustomerOrder.Place`:
- خطوط را بر اساس `SellerId` گروه می‌کند
- `SellerOrderGroup.Create` + `AddItem`
- `TotalAmount` جمع همهٔ Lineها با `Money`

```mermaid
flowchart TB
  Cart[ShoppingCart items from Seller A/B] --> Place[CustomerOrder.Place]
  Place --> G1[SellerOrderGroup A]
  Place --> G2[SellerOrderGroup B]
  Place --> Pay[Single PaymentTransaction]
  Place --> Res[Reservations per product]
```

## پیامد معماری

- یک Payment برای کل سفارش (ساده برای آموزش؛ تسویه با Seller جدا می‌تواند بعداً Accounting باشد)
- Fulfillment می‌تواند per `SellerOrderGroup` پیش برود
- Authorization فروشنده باید فقط گروه خودش را ببیند (`ResourceOwnershipHelpers`)

## فایل‌ها

- `CustomerOrder.cs`, `SellerOrderGroup.cs`, `OrderItem.cs`
- `CheckoutProcessManager` (خطوط از Cart snapshot)
- `OrderPlacedIntegrationEvent` شامل `SellerId` در items
