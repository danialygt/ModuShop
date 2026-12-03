# ADR-007: Host Composition

- Status: Accepted
- Date: 2026-03-12

## Context

باید یک نقطهٔ ترکیب برای DI، Endpoint، Auth، Hangfire و Initialize DB وجود داشته باشد بدون اینکه منطق کسب‌وکار داخل Host پخش شود.

## Decision

- `ModuShop.Api` — Entry point نازک (`Program.cs`)
- `ModuShop.Bootstrapper` — `ModuleRegistration`, `EndpointRegistration`, `DatabaseInitializer`
- هر ماژول `AddXxxModule` در Infrastructure خودش
- Composition Root مجاز است به همه Infrastructureها ارجاع دهد؛ ماژول‌ها به هم نه

## Consequences

Host تنها جایی است که «همه چیز را می‌بیند». تست معماری باید Host را از قواعد بین‌ماژولی مستثنی بداند.

## Alternatives

هر ماژول Self-hosted Microservice — خلاف هدف پروژه.
