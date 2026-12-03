# نمای کلی معماری Modular Monolith

## هدف

یک سیستم تجارت الکترونیک آموزشی با **یک Process / یک Deployable**، اما با مرزهای ماژول شبیه Microservice، تا بتوان بعداً ماژول‌ها را جدا کرد بدون بازنویسی کامل Domain.

## قوانین لایه داخل هر ماژول

```
Presentation → Application → Domain
       ↓            ↓
 Infrastructure  (implementations)
```

- **Domain** فقط به BuildingBlocks.Domain وابسته است؛ هیچ ارجاعی به Infrastructure یا Framework persistence ندارد.
- **Application** use-caseها، Validatorها و Portها را تعریف می‌کند؛ به Infrastructure ارجاع نمی‌دهد.
- **Infrastructure** EF Core، Outbox/Inbox، Module API implementations و DI را پیاده می‌کند.
- **Presentation** Minimal API endpointها را expose می‌کند.

## قوانین بین ماژول‌ها

1. ماژول A نباید به `*.Infrastructure` ماژول B ارجاع دهد.
2. ارتباط sync فقط از طریق **Module API**های تعریف‌شده در `BuildingBlocks.Contracts`.
3. ارتباط async از طریق **Integration Event** + Outbox/Inbox.
4. هر ماژول Schema دیتابیس خودش را دارد (مثلاً `inventory`, `order`, `payment`).
5. Foreign Key بین Schemaها ممنوع است؛ فقط شناسه‌ها رد و بدل می‌شوند.
6. BuildingBlocks نباید به Modules ارجاع دهد.

## Host

`ModuShop.Api` / `ModuShop.Bootstrapper` ماژول‌ها را ثبت می‌کند، Auth/JWT، CORS، Health Checks و UI Scalar/Swagger را wired می‌کند.

## Frontend

`frontend/modushop-web` به `http://localhost:5088` (یا `VITE_API_URL`) وصل می‌شود و نقش‌های Customer / Seller / Admin را در Navigation اعمال می‌کند.
