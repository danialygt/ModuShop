#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$ROOT"

mods=(
  Identity Catalog Pricing Inventory Cart Order Payment Promotion Shipping
  Notification Accounting Review Document Audit Reporting Customer Seller Return
)

for mod in "${mods[@]}"; do
  if [ "$mod" = "Identity" ]; then
    proj="src/Modules/Identity/ModuShop.Modules.Identity.Infrastructure/ModuShop.Modules.Identity.Infrastructure.csproj"
    ctx="ModuShop.Modules.Identity.Infrastructure.Persistence.IdentityDbContext"
  else
    proj="src/Modules/$mod/ModuShop.Modules.$mod.Infrastructure/ModuShop.Modules.$mod.Infrastructure.csproj"
    ctx="ModuShop.Modules.$mod.Infrastructure.Persistence.${mod}DbContext"
  fi
  echo "Applying migrations for $mod"
  dotnet ef database update --project "$proj" --context "$ctx"
done
