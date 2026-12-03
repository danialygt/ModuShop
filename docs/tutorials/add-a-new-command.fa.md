# آموزش: افزودن Command جدید

## هدف

یک use-case نوشتنی با CQRS/MediatR.

## مراحل (نمونه: شبیه `StartCheckoutCommand`)

1. پوشه در `*.Application/Commands/YourCommand/`.
2. Record فرمان: `YourCommand : ICommand<Result<T>>` یا `ICommand<Result>`.
3. Validator با FluentValidation (pipeline `ValidationBehavior` خودکار است).
4. Handler: `ICommandHandler<...>` — Aggregate را لود/ساخته، متد دامنه را صدا بزن، از طریق Repository/UoW ذخیره کن.
5. در صورت نیاز Module API از Contracts inject کن (مثل `CheckoutProcessManager`).
6. Endpoint مربوط را به `IMediator.Send` وصل کن.
7. Unit Test برای قوانین Domain؛ در صورت I/O، Integration Test.

## نبایدها

- منطق Invariant را فقط در Handler نگذارید اگر به Aggregate تعلق دارد (`CustomerOrder.Confirm`).
- از DbContext ماژول دیگر استفاده نکنید.
