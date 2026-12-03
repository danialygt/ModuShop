# ModuShop

Educational **modular monolith** multi-vendor e-commerce reference on .NET 8 with a React frontend.

## Quick start

```bash
# Infrastructure
cd infra/docker && docker compose up -d sqlserver redis minio

# API (http://localhost:5088)
dotnet run --project src/Host/ModuShop.Api --urls http://localhost:5088

# Web UI
cd frontend/modushop-web && npm install && npm run dev
```

Copy `.env.example` for local configuration. Never commit real secrets.

### Demo users (Development seed)

| Email | Password | Role |
| --- | --- | --- |
| `admin@modushop.local` | `ModuShop_Demo1!` | Admin |
| `seller@modushop.local` | `ModuShop_Demo1!` | Seller |
| `customer@modushop.local` | `ModuShop_Demo1!` | Customer |

## Layout

- `src/BuildingBlocks` — shared kernels and contracts
- `src/Modules` — bounded contexts (Catalog, Inventory, Order, Payment, …)
- `src/Host` — composition root / API
- `frontend/modushop-web` — Vite + React + TypeScript UI
- `tests` — unit, architecture, integration (Testcontainers), e2e stubs
- `docs` — Persian documentation (English technical terms kept)

## Docs

- Overview index: [docs/README.fa.md](docs/README.fa.md)
- Implementation plan: [docs/IMPLEMENTATION-PLAN.fa.md](docs/IMPLEMENTATION-PLAN.fa.md)
- Honest status: [docs/PROJECT-STATUS.fa.md](docs/PROJECT-STATUS.fa.md)
