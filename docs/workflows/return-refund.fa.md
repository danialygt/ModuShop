# Workflow: Return / Refund

## هدف

مرجوعی جزئی/کامل با State machine و Compensation در صورت شکست Refund.

## مدل

- Aggregate: `ReturnRequest`
- Saga: `ReturnSaga` (Started → Approved → Inspected → RefundInitiated → Completed)
- Integration: `ReturnApprovedIntegrationEvent` (`returning.approved`)

```mermaid
stateDiagram-v2
  [*] --> Started
  Started --> Approved
  Approved --> Inspected
  Inspected --> RefundInitiated
  RefundInitiated --> Completed
  Approved --> Compensating: failure
  Compensating --> Compensated
  Compensating --> Failed
```

## فایل‌ها

- `Return.Domain/Entities/ReturnRequest.cs`
- `Return.Domain/Sagas/ReturnSaga.cs`
- `ReturnConfigurations.cs`
- Contracts: `ReturnApprovedIntegrationEvent`

## یادداشت وضعیت

کد Saga موجود است؛ E2E کامل در PROJECT-STATUS هنوز ناقص علامت خورده است.
