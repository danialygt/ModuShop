# ۱۷ — امنیت

## مفهوم چیست؟

Authentication (کیست؟)، Authorization (اجازه دارد؟)، و حفاظت از دادهٔ چندفروشنده (Seller فقط دادهٔ خودش).

## چرا لازم است؟

پلتفرم Multi-Vendor بدون مرز امنیتی، نشت سفارش/موجودی بین فروشنده‌ها دارد.

## چه مشکلی را حل می‌کند؟

Endpointهای باز، نقش‌های مبهم، و IDOR (دسترسی به resource با حدس Guid).

## چگونه در ModuShop پیاده شده؟

### Identity
- ماژول `Identity` با ASP.NET Core Identity
- JWT + Refresh (طبق وضعیت پروژه)
- نقش‌ها در `AppRoles` و Seed توسط `IdentitySeeder`
- `IdentityEndpoints.cs`

### Authorization helpers
- `ResourceOwnershipHelpers.cs` در Identity Presentation — بررسی مالکیت resource

### Host
- ثبت Auth در Bootstrapper/Api
- Frontend نقش‌های Customer / Seller / Admin را در Navigation اعمال می‌کند

اصول آموزشی:
- Authorization در Application/Endpoint بر اساس Claim و Ownership
- عدم اعتماد به SellerId از Body بدون تطبیق با User
- Secretها در appsettings نمونه؛ `.env.example`؛ عدم Commit رمز واقعی production

```mermaid
flowchart TB
  User -->|JWT| API
  API --> AuthZ{Role + Ownership}
  AuthZ -->|Customer| OwnOrders
  AuthZ -->|Seller| OwnSellerGroups
  AuthZ -->|Admin| Broad
```

## فایل‌های پیاده‌سازی

- `IdentitySeeder.cs`
- `IdentityEndpoints.cs`
- `ResourceOwnershipHelpers.cs`
- `ModuleRegistration.AddIdentityModule`
- Frontend auth navigation در `frontend/modushop-web`

## جایگزین‌ها

- API Key سراسری برای همه — ناکافی
- فقط UI hiding بدون server check — ناامن
- سرویس Identity جدا (Microservice) — آیندهٔ استخراج

## Trade-offها

Identity داخل Monolith ساده است؛ اگر بعداً SSO سازمانی لازم شود ممکن است استخراج شود.

## اشتباهات رایج

- `[AllowAnonymous]` روی callback پرداخت بدون امضا/secret
- اعتماد به فیلد SellerId در DTO
- لاگ کردن Token یا رمز

## تفاوت با Microservices

Gateway مرکزی + token propagation بین سرویس‌ها؛ Ownership check همچنان در هر سرویس لازم است (Zero Trust داخلی).
