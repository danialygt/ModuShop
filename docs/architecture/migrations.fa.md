# Migrationهای per-module

هر ماژول Infrastructure مالک Migration خودش است:

- پوشه: `src/Modules/<Module>/...Infrastructure/Persistence/Migrations`
- جدول تاریخچه: `__EFMigrationsHistory` داخل schema همان ماژول
- Design-time factory: `*DbContextFactory.cs`

## تولید دوباره

```bash
dotnet ef migrations add <Name> \
  --project src/Modules/Inventory/ModuShop.Modules.Inventory.Infrastructure \
  --context ModuShop.Modules.Inventory.Infrastructure.Persistence.InventoryDbContext \
  --output-dir Persistence/Migrations
```

در Development، `DatabaseInitializer` با `MigrateAsync` migrationهای pending را اعمال می‌کند.
Identity seeder فقط داده می‌سازد و schema را خودش EnsureCreated نمی‌کند.

## Document storage

- پیش‌فرض: `DocumentStorage:Provider=Local` (فایل محلی)
- اختیاری: `Minio` با تنظیمات بخش `Minio` در appsettings
- API آپلود: `POST /api/documents/upload` (multipart)
