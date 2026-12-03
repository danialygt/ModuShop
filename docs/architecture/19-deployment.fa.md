# ۱۹ — استقرار و تجربهٔ توسعه‌دهنده

## مفهوم چیست؟

یک Artifact برای API Host، زیرساخت محلی با Docker Compose (SQL Server، و سرویس‌های اختیاری Redis/MinIO)، و مسیر مشخص برای Frontend.

## چرا لازم است؟

مرجع آموزشی باید با چند دستور بالا بیاید؛ وگرنه تمرکز از معماری به Setup منحرف می‌شود.

## چه مشکلی را حل می‌کند؟

«روی ماشین من کار می‌کند» بدون Compose و Health Check.

## چگونه در ModuShop پیاده شده؟

- `infra/docker/docker-compose.yml`
- `infra/docker/Dockerfile.api`
- Host: `dotnet run --project src/Host/ModuShop.Api`
- Hangfire dashboard: `/hangfire`
- Scalar/OpenAPI از Host
- Frontend: `frontend/modushop-web` با Vite
- Seed: `IdentitySeeder` + `DatabaseInitializer`
- Connection strings در `appsettings.json` / Development

```mermaid
flowchart LR
  Dev --> Compose[docker compose]
  Compose --> SQL[(SQL Server)]
  Compose --> API[ModuShop.Api]
  Compose --> MinIO[MinIO optional]
  UI[Vite React] --> API
```

دستورات مستند در `docs/tutorials/getting-started.fa.md`.

## فایل‌های پیاده‌سازی

- `infra/docker/*`
- `src/Host/ModuShop.Api/Program.cs`
- `ModuleRegistration.cs` (Hangfire)
- `DatabaseInitializer.cs`, `IdentitySeeder.cs`

## جایگزین‌ها

- Kubernetes از روز اول — رد برای این مرجع
- Database per module container — اختیاری آموزشی، نه پیش‌فرض

## Trade-offها

EnsureCreated/seed برای Dev سریع است؛ Production نیاز به Migration کنترل‌شده دارد (هنوز در PROJECT-STATUS به‌عنوان باقیمانده ذکر شده).

## اشتباهات رایج

- Commit کردن رمز واقعی
- اجرای Migration مخرب خودکار در Startup production
- فراموش کردن Hangfire schema/storage

## تفاوت با Microservices

به‌جای یک Compose service برای API، N سرویس + Service mesh. اینجا یک API container کافی است.
