# چالش 01: دسترسی مستقیم DbContext بین ماژول‌ها

## صورت‌مسئله
Order برای خواندن موجودی، `InventoryDbContext` را inject می‌کند.

## پیاده‌سازی ساده‌لوحانه
```csharp
// ❌ فقط در docs/challenges — نه در src
public class PlaceOrderHandler {
  private readonly InventoryDbContext _inventoryDb; // foreign DbContext
}
```

## چرا بد است؟
مرز Ownership می‌شکند؛ Architecture test باید fail شود؛ استخراج Inventory غیرممکن می‌شود.

## پیاده‌سازی درست
استفاده از `IInventoryModuleApi` (مثل `CheckoutProcessManager`).

## تست
`ModuleBoundaryTests.Modules_Should_Not_Reference_Other_Modules_Infrastructure`.


## توضیح فارسی خلاصه
این آزمایش نشان می‌دهد چگونه نقض یک قانون معماری در Modular Monolith به مشکل عملی (coupling، از دست رفتن داده، oversell، یا عدم استخراج) منجر می‌شود و ModuShop چگونه با کد واقعی از آن جلوگیری می‌کند.
