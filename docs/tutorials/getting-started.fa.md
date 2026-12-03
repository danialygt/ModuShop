# راهنمای شروع کار

## پیش‌نیازها

- .NET 8 SDK
- Node.js 20+
- Docker (فقط برای Integration Tests با Testcontainers.MsSql)

## Backend

```bash
cd /path/to/ModuShop
dotnet restore ModuShop.sln
dotnet build ModuShop.sln
dotnet run --project src/Host/ModuShop.Api --launch-profile http
```

API روی `http://localhost:5088` بالا می‌آید.

## Frontend

```bash
cd frontend/modushop-web
cp .env.example .env
npm install
npm run dev
```

UI به `VITE_API_URL` (پیش‌فرض همان 5088) وصل می‌شود. اگر API خاموش باشد، صفحهٔ Login دکمه‌های Demo Role دارد.

## تست‌ها

```bash
dotnet test tests/UnitTests/ModuShop.UnitTests
dotnet test tests/ArchitectureTests/ModuShop.ArchitectureTests
dotnet test tests/IntegrationTests/ModuShop.IntegrationTests   # بدون Docker → Skip
dotnet test tests/EndToEndTests/ModuShop.EndToEndTests         # stubهای مستندشده
```

## مطالعهٔ پیشنهادی

1. `docs/architecture/01-overview.fa.md`
2. `docs/workflows/checkout-sequence.fa.md`
3. `docs/architecture/12-transaction-management.fa.md`
