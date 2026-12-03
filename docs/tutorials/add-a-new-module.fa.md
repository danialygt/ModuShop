# آموزش: افزودن ماژول جدید

## هدف

یک ماژول کسب‌وکار جدید با چهار پروژه و Schema جدا، مطابق الگوی موجود (مثلاً Order/Inventory).

## مراحل

1. **ساخت پروژه‌ها** زیر `src/Modules/YourModule/`:
   - `ModuShop.Modules.YourModule.Domain`
   - `...Application`
   - `...Infrastructure`
   - `...Presentation`
2. **ProjectReferenceها** مطابق قوانین سند `04-dependency-rules.fa.md`.
3. **Domain**: Aggregate ریشه (حتی اگر نازک) ارث‌بر از `AggregateRoot<Guid>`.
4. **Infrastructure**: `YourModuleDbContext : ModuleDbContextBase` با `Schema => "yourmodule"`.
5. **DI**: `AddYourModuleModule(IServiceCollection, IConfiguration)` شبیه `OrderModuleDependencyInjection`.
6. **Presentation**: `YourModuleEndpoints` Minimal API.
7. **Host**: ثبت در `ModuleRegistration` و `EndpointRegistration`.
8. **Solution**: افزودن به `ModuShop.sln`.
9. **Architecture tests** را اجرا کنید؛ ارجاع غیرمجاز باید fail شود.
10. در صورت نیاز Contract: Interface در `BuildingBlocks.Contracts` — نه Entity عمومی.

## چک‌لیست

- [ ] هیچ ارجاعی به Infrastructure ماژول دیگر
- [ ] Outbox/Inbox از base context ارث می‌برند
- [ ] Seed/Initialize در `DatabaseInitializer` در صورت نیاز

## مرجع

الگوی غنی: Inventory/Order/Payment. الگوی اسکلت: Audit/Reporting Root.
