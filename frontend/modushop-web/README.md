# ModuShop Web

Vite + React + TypeScript frontend for the ModuShop educational modular monolith.

## Stack

- Vite / React 19 / TypeScript
- React Router
- TanStack Query

## Setup

```bash
cd frontend/modushop-web
cp .env.example .env
npm install
npm run dev
```

Default API base URL: `http://localhost:5088` (override with `VITE_API_URL`).

## Pages

| Route | Page | Roles |
| --- | --- | --- |
| `/` | Catalog | public |
| `/products/:id` | Product details | public |
| `/login`, `/register` | Auth | public |
| `/cart`, `/checkout`, `/payment/:orderId`, `/orders` | Commerce | authenticated customer |
| `/seller` | Seller products + inventory | Seller / Admin |
| `/admin` | Reports stub | Admin |

Demo login buttons on the Login page work offline when the API is unavailable.

## Scripts

- `npm run dev` — local development
- `npm run build` — production build
- `npm run preview` — preview the build
