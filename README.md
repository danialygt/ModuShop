# ModuShop

Educational **modular monolith** e-commerce sample on .NET 8 with a React frontend.

## Quick start

```bash
# API (http://localhost:5088)
dotnet run --project src/Host/ModuShop.Api --launch-profile http

# Web UI
cd frontend/modushop-web && npm install && npm run dev
```

## Layout

- `src/BuildingBlocks` — shared kernels and contracts
- `src/Modules` — bounded contexts (Catalog, Inventory, Order, Payment, …)
- `src/Host` — composition root / API
- `frontend/modushop-web` — Vite + React + TypeScript UI
- `tests` — unit, architecture (ArchUnitNET), integration (Testcontainers), e2e stubs
- `docs` — Persian documentation (English technical terms kept)

## Docs

Start here: **[docs/README.fa.md](docs/README.fa.md)**
