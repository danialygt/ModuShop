# آموزش: افزودن API Endpoint

## هدف

Minimal API در Presentation ماژول، بدون منطق دامنه در Endpoint.

## مراحل (الگو: `OrderEndpoints`, `PaymentEndpoints`, `InventoryEndpoints`)

1. متد extension مثلاً `MapOrderEndpoints(this IEndpointRouteBuilder)`.
2. Endpoint فقط Auth/Binding/ارسال به MediatR.
3. ثبت در `EndpointRegistration` Bootstrapper.
4. ProblemDetails برای خطاها؛ برنگرداندن Exception داخلی.
5. برای دادهٔ حساس Seller/Customer از `ResourceOwnershipHelpers` یا سیاست نقش استفاده کنید.
6. OpenAPI/Scalar به‌صورت خودکار از Host در دسترس است.

## چک‌لیست امنیتی

- [ ] نقش لازم
- [ ] Ownership
- [ ] Idempotency برای POSTهای حساس (پرداخت)
