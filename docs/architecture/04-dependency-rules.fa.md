# ۰۴ — قوانین وابستگی (Dependency Rules)

## مفهوم چیست؟

مجموعهٔ قواعدی که مشخص می‌کند **کدام پروژه مجاز است به کدام پروژه ارجاع دهد**. این قواعد ستون فقرات Modular Monolith هستند.

## چرا لازم است؟

کامپایلر به‌تنهایی مرز کسب‌وکار را enforce نمی‌کند؛ باید قواعد صریح و تست‌پذیر داشته باشیم.

## چه مشکلی را حل می‌کند؟

چرخه‌های وابستگی، نشت Infrastructure به Domain، و BuildingBlocks آلوده به منطق کسب‌وکار.

## چگونه در ModuShop پیاده شده؟

### قوانین لایه (داخل ماژول)
1. Domain → فقط `BuildingBlocks.Domain`
2. Application → Domain + `BuildingBlocks.Application` + `BuildingBlocks.Contracts`
3. Infrastructure → Application + Domain + `BuildingBlocks.Infrastructure`
4. Presentation → Application (+ گاهی ثبت Infrastructure از Host)

### قوانین بین‌ماژولی
1. ممنوع: `Modules.A.*` → `Modules.B.Infrastructure`
2. ممنوع: `Modules.A.*` → `Modules.B.Domain` / `Application`
3. مجاز: هر ماژول → `BuildingBlocks.Contracts`
4. ممنوع: `BuildingBlocks.*` → `Modules.*`

### قوانین Host
- `ModuShop.Bootstrapper` همه ماژول‌ها را ثبت می‌کند (`AddOrderModule`, …).
- `ModuShop.Api` فقط Host است؛ منطق کسب‌وکار ندارد.

```mermaid
flowchart BT
  Domain --> BBDomain[BuildingBlocks.Domain]
  Application --> Domain
  Application --> BBApp[BuildingBlocks.Application]
  Application --> Contracts[BuildingBlocks.Contracts]
  Infrastructure --> Application
  Infrastructure --> BBInfra[BuildingBlocks.Infrastructure]
  Presentation --> Application
  Host --> Presentation
  Host --> Infrastructure
```

## فایل‌های پیاده‌سازی

- `tests/ArchitectureTests/ModuShop.ArchitectureTests/ModuleBoundaryTests.cs`
- `tests/ArchitectureTests/ModuShop.ArchitectureTests/ArchUnitLayerTests.cs`
- csprojهای هر ماژول (ProjectReferenceها)
- `ModuleRegistration.cs`

### وابستگی‌های مجاز (خلاصه مستند)
| از | به |
| --- | --- |
| `*.Domain` | `BuildingBlocks.Domain` |
| `*.Application` | Domain خود، Contracts، BuildingBlocks.Application/Domain |
| `*.Infrastructure` | Application/Domain خود، BuildingBlocks.*, Contracts |
| `*.Presentation` | Application خود (و DI ماژول) |
| Host | همه Infrastructure/Presentation برای composition |
| ماژول دیگر | فقط از طریق Contracts |

## جایگزین‌ها

- فقط Convention بدون تست (شکننده)
- Roslyn Analyzer سفارشی (قوی‌تر، هزینهٔ بیشتر)
- NetArchTest / ArchUnitNET (در این repo ترکیبی از reflection guards استفاده شده)

## Trade-offها

قواعد سخت = اصطکاک اولیه برای feature جدید، اما حفظ قابلیت استخراج و تست‌پذیری بلندمدت.

## اشتباهات رایج

- اضافه کردن reference «موقت» به Infrastructure ماژول دیگر برای یک Query.
- انتقال Entity کسب‌وکار به BuildingBlocks.
- Circular reference بین دو Application project.

## تفاوت با Microservices

در Microservice، وابستگی compile-time بین سرویس‌ها معمولاً وجود ندارد؛ فقط Client SDK یا Event contract. اینجا ProjectReference وجود دارد ولی باید به Contracts محدود شود تا مسیر استخراج باز بماند.
