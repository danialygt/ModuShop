#!/usr/bin/env python3
"""Generate pragmatic module skeletons for ModuShop modular monolith."""
from __future__ import annotations

import os
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MODULES = ROOT / "src" / "Modules"
CONTRACTS = ROOT / "src" / "BuildingBlocks" / "ModuShop.BuildingBlocks.Contracts"

SCHEMA = {
    "Identity": "identity",
    "Customer": "customer",
    "Seller": "seller",
    "Catalog": "catalog",
    "Pricing": "pricing",
    "Promotion": "promotion",
    "Inventory": "inventory",
    "Cart": "cart",
    "Order": "order",
    "Payment": "payment",
    "Shipping": "shipping",
    "Review": "review",
    "Return": "returning",
    "Accounting": "accounting",
    "Notification": "notification",
    "Document": "document",
    "Audit": "audit",
    "Reporting": "reporting",
}


def write(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(content.strip() + "\n", encoding="utf-8")


def module_dbcontext(name: str, schema: str) -> str:
    return f'''using MediatR;
using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.Modules.{name}.Domain.Entities;

namespace ModuShop.Modules.{name}.Infrastructure.Persistence;

public sealed class {name}DbContext : ModuleDbContextBase
{{
    public {name}DbContext(DbContextOptions<{name}DbContext> options, IPublisher publisher)
        : base(options, publisher)
    {{
    }}

    protected override string Schema => "{schema}";

    public DbSet<{name}Root> Roots => Set<{name}Root>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {{
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof({name}DbContext).Assembly);
    }}
}}
'''


def entity_config(name: str, schema: str) -> str:
    return f'''using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModuShop.Modules.{name}.Domain.Entities;

namespace ModuShop.Modules.{name}.Infrastructure.Persistence.Configurations;

public sealed class {name}RootConfiguration : IEntityTypeConfiguration<{name}Root>
{{
    public void Configure(EntityTypeBuilder<{name}Root> builder)
    {{
        builder.ToTable("{name}Roots", "{schema}");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }}
}}
'''


def domain_entity(name: str) -> str:
    return f'''using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.{name}.Domain.Events;

namespace ModuShop.Modules.{name}.Domain.Entities;

public sealed class {name}Root : AggregateRoot<Guid>
{{
    private {name}Root()
    {{
    }}

    public string Name {{ get; private set; }} = string.Empty;
    public string Status {{ get; private set; }} = "Draft";
    public DateTime CreatedAtUtc {{ get; private set; }}
    public byte[] RowVersion {{ get; private set; }} = Array.Empty<byte>();

    public static {name}Root Create(string name)
    {{
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("{name.lower()}.name_required", "Name is required.");

        var entity = new {name}Root
        {{
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        }};

        entity.RaiseDomainEvent(new {name}CreatedDomainEvent(entity.Id, entity.Name));
        return entity;
    }}

    public void Deactivate()
    {{
        if (Status == "Inactive")
            return;
        Status = "Inactive";
        RaiseDomainEvent(new {name}DeactivatedDomainEvent(Id));
    }}
}}
'''


def domain_events(name: str) -> str:
    return f'''using ModuShop.BuildingBlocks.Domain.Abstractions;

namespace ModuShop.Modules.{name}.Domain.Events;

public sealed record {name}CreatedDomainEvent(Guid {name}Id, string Name) : IDomainEvent
{{
    public Guid EventId {{ get; }} = Guid.NewGuid();
    public DateTime OccurredOnUtc {{ get; }} = DateTime.UtcNow;
}}

public sealed record {name}DeactivatedDomainEvent(Guid {name}Id) : IDomainEvent
{{
    public Guid EventId {{ get; }} = Guid.NewGuid();
    public DateTime OccurredOnUtc {{ get; }} = DateTime.UtcNow;
}}
'''


def create_command(name: str) -> str:
    return f'''using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.{name}.Domain.Entities;
using ModuShop.Modules.{name}.Infrastructure.Persistence;

namespace ModuShop.Modules.{name}.Application.Commands.Create{name};

public sealed record Create{name}Command(string Name) : ICommand<Guid>;

public sealed class Create{name}CommandValidator : AbstractValidator<Create{name}Command>
{{
    public Create{name}CommandValidator()
    {{
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }}
}}

public sealed class Create{name}CommandHandler : ICommandHandler<Create{name}Command, Guid>
{{
    private readonly {name}DbContext _db;

    public Create{name}CommandHandler({name}DbContext db) => _db = db;

    public async Task<Result<Guid>> Handle(Create{name}Command request, CancellationToken cancellationToken)
    {{
        var entity = {name}Root.Create(request.Name);
        await _db.Roots.AddAsync(entity, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }}
}}
'''


def get_query(name: str) -> str:
    return f'''using Microsoft.EntityFrameworkCore;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.{name}.Infrastructure.Persistence;

namespace ModuShop.Modules.{name}.Application.Queries.Get{name};

public sealed record Get{name}Query(Guid Id) : IQuery<{name}Dto>;

public sealed record {name}Dto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class Get{name}QueryHandler : IQueryHandler<Get{name}Query, {name}Dto>
{{
    private readonly {name}DbContext _db;

    public Get{name}QueryHandler({name}DbContext db) => _db = db;

    public async Task<Result<{name}Dto>> Handle(Get{name}Query request, CancellationToken cancellationToken)
    {{
        var entity = await _db.Roots.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (entity is null)
            return Result.Failure<{name}Dto>("{name.lower()}.not_found", "{name} not found.");

        return Result.Success(new {name}Dto(entity.Id, entity.Name, entity.Status, entity.CreatedAtUtc));
    }}
}}
'''


def dependency_injection(name: str, schema: str) -> str:
    return f'''using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.{name}.Infrastructure.Persistence;

namespace ModuShop.Modules.{name}.Infrastructure;

public static class {name}ModuleDependencyInjection
{{
    public static IServiceCollection Add{name}Module(this IServiceCollection services, IConfiguration configuration)
    {{
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<{name}DbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {{
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "{schema}");
            }}));

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<{name}DbContext>()));

        return services;
    }}
}}
'''


def presentation(name: str) -> str:
    return f'''using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.Modules.{name}.Application.Commands.Create{name};
using ModuShop.Modules.{name}.Application.Queries.Get{name};

namespace ModuShop.Modules.{name}.Presentation;

public static class {name}Endpoints
{{
    public static IEndpointRouteBuilder Map{name}Endpoints(this IEndpointRouteBuilder app)
    {{
        var group = app.MapGroup("/api/{name.lower()}").WithTags("{name}");

        group.MapPost("/", async (Create{name}Command command, ISender sender) =>
        {{
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/{name.lower()}/{{result.Value}}", new {{ id = result.Value }})
                : Results.BadRequest(new {{ error = result.ErrorCode, message = result.ErrorMessage }});
        }});

        group.MapGet("/{{id:guid}}", async (Guid id, ISender sender) =>
        {{
            var result = await sender.Send(new Get{name}Query(id));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new {{ error = result.ErrorCode, message = result.ErrorMessage }});
        }});

        return app;
    }}
}}
'''


def ensure_framework_refs(name: str) -> None:
    # Presentation needs ASP.NET shared framework
    csproj = MODULES / name / f"ModuShop.Modules.{name}.Presentation" / f"ModuShop.Modules.{name}.Presentation.csproj"
    text = csproj.read_text(encoding="utf-8")
    if "Microsoft.AspNetCore.App" not in text:
        text = text.replace(
            "</Project>",
            """  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>
</Project>
""",
        )
        csproj.write_text(text, encoding="utf-8")

    # Application needs FluentValidation + EF for query handlers that touch DbContext in this skeleton
    # Infrastructure Application cross-ref: Create command handler references Infrastructure - ARCH VIOLATION
    # Fix: handlers should use repository interfaces. For skeleton we'll put repository in Application abstractions.
    app_csproj = MODULES / name / f"ModuShop.Modules.{name}.Application" / f"ModuShop.Modules.{name}.Application.csproj"
    # Application must NOT reference Infrastructure. Rewrite commands to use I{name}Repository.


def create_command_with_repo(name: str) -> str:
    return f'''using FluentValidation;
using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.{name}.Application.Abstractions;
using ModuShop.Modules.{name}.Domain.Entities;

namespace ModuShop.Modules.{name}.Application.Commands.Create{name};

public sealed record Create{name}Command(string Name) : ICommand<Guid>;

public sealed class Create{name}CommandValidator : AbstractValidator<Create{name}Command>
{{
    public Create{name}CommandValidator()
    {{
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }}
}}

public sealed class Create{name}CommandHandler : ICommandHandler<Create{name}Command, Guid>
{{
    private readonly I{name}Repository _repository;
    private readonly I{name}UnitOfWork _unitOfWork;

    public Create{name}CommandHandler(I{name}Repository repository, I{name}UnitOfWork unitOfWork)
    {{
        _repository = repository;
        _unitOfWork = unitOfWork;
    }}

    public async Task<Result<Guid>> Handle(Create{name}Command request, CancellationToken cancellationToken)
    {{
        var entity = {name}Root.Create(request.Name);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(entity.Id);
    }}
}}
'''


def get_query_with_repo(name: str) -> str:
    return f'''using ModuShop.BuildingBlocks.Application.Abstractions.Messaging;
using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.Modules.{name}.Application.Abstractions;

namespace ModuShop.Modules.{name}.Application.Queries.Get{name};

public sealed record Get{name}Query(Guid Id) : IQuery<{name}Dto>;

public sealed record {name}Dto(Guid Id, string Name, string Status, DateTime CreatedAtUtc);

public sealed class Get{name}QueryHandler : IQueryHandler<Get{name}Query, {name}Dto>
{{
    private readonly I{name}ReadStore _readStore;

    public Get{name}QueryHandler(I{name}ReadStore readStore) => _readStore = readStore;

    public async Task<Result<{name}Dto>> Handle(Get{name}Query request, CancellationToken cancellationToken)
    {{
        var dto = await _readStore.GetByIdAsync(request.Id, cancellationToken);
        if (dto is null)
            return Result.Failure<{name}Dto>("{name.lower()}.not_found", "{name} not found.");
        return Result.Success(dto);
    }}
}}
'''


def app_abstractions(name: str) -> str:
    return f'''using ModuShop.Modules.{name}.Application.Queries.Get{name};
using ModuShop.Modules.{name}.Domain.Entities;

namespace ModuShop.Modules.{name}.Application.Abstractions;

public interface I{name}Repository
{{
    Task<{name}Root?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync({name}Root aggregate, CancellationToken cancellationToken = default);
}}

public interface I{name}UnitOfWork
{{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}}

public interface I{name}ReadStore
{{
    Task<{name}Dto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}}
'''


def infrastructure_repos(name: str) -> str:
    return f'''using Microsoft.EntityFrameworkCore;
using ModuShop.Modules.{name}.Application.Abstractions;
using ModuShop.Modules.{name}.Application.Queries.Get{name};
using ModuShop.Modules.{name}.Domain.Entities;
using ModuShop.Modules.{name}.Infrastructure.Persistence;

namespace ModuShop.Modules.{name}.Infrastructure.Persistence;

public sealed class {name}Repository : I{name}Repository
{{
    private readonly {name}DbContext _db;

    public {name}Repository({name}DbContext db) => _db = db;

    public Task<{name}Root?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Roots.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync({name}Root aggregate, CancellationToken cancellationToken = default)
        => await _db.Roots.AddAsync(aggregate, cancellationToken);
}}

public sealed class {name}UnitOfWork : I{name}UnitOfWork
{{
    private readonly {name}DbContext _db;

    public {name}UnitOfWork({name}DbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}}

public sealed class {name}ReadStore : I{name}ReadStore
{{
    private readonly {name}DbContext _db;

    public {name}ReadStore({name}DbContext db) => _db = db;

    public async Task<{name}Dto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {{
        return await _db.Roots.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new {name}Dto(x.Id, x.Name, x.Status, x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }}
}}
'''


def dependency_injection_full(name: str, schema: str) -> str:
    return f'''using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuShop.BuildingBlocks.Infrastructure.Persistence;
using ModuShop.BuildingBlocks.Infrastructure.Persistence.Outbox;
using ModuShop.Modules.{name}.Application.Abstractions;
using ModuShop.Modules.{name}.Infrastructure.Persistence;

namespace ModuShop.Modules.{name}.Infrastructure;

public static class {name}ModuleDependencyInjection
{{
    public static IServiceCollection Add{name}Module(this IServiceCollection services, IConfiguration configuration)
    {{
        var connectionString = configuration.GetConnectionString("ModuShop")
            ?? throw new InvalidOperationException("Connection string 'ModuShop' is missing.");

        services.AddDbContext<{name}DbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {{
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "{schema}");
            }}));

        services.AddScoped<I{name}Repository, {name}Repository>();
        services.AddScoped<I{name}UnitOfWork, {name}UnitOfWork>();
        services.AddScoped<I{name}ReadStore, {name}ReadStore>();

        services.AddScoped<ModuleDbContextAccessor>(_ =>
            new ModuleDbContextAccessor(sp => sp.GetRequiredService<{name}DbContext>()));

        return services;
    }}
}}
'''


def patch_infra_csproj(name: str) -> None:
    csproj = MODULES / name / f"ModuShop.Modules.{name}.Infrastructure" / f"ModuShop.Modules.{name}.Infrastructure.csproj"
    text = csproj.read_text(encoding="utf-8")
    if "Microsoft.EntityFrameworkCore.SqlServer" not in text:
        text = text.replace(
            "</Project>",
            """  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="MediatR" />
  </ItemGroup>
</Project>
""",
        )
        csproj.write_text(text, encoding="utf-8")

    app = MODULES / name / f"ModuShop.Modules.{name}.Application" / f"ModuShop.Modules.{name}.Application.csproj"
    text = app.read_text(encoding="utf-8")
    if "FluentValidation" not in text:
        text = text.replace(
            "</Project>",
            """  <ItemGroup>
    <PackageReference Include="FluentValidation" />
    <PackageReference Include="FluentValidation.DependencyInjectionExtensions" />
    <PackageReference Include="MediatR" />
  </ItemGroup>
</Project>
""",
        )
        app.write_text(text, encoding="utf-8")


def generate_module(name: str) -> None:
    schema = SCHEMA[name]
    base = MODULES / name
    write(base / f"ModuShop.Modules.{name}.Domain/Entities/{name}Root.cs", domain_entity(name))
    write(base / f"ModuShop.Modules.{name}.Domain/Events/{name}DomainEvents.cs", domain_events(name))
    write(base / f"ModuShop.Modules.{name}.Application/Abstractions/I{name}Abstractions.cs", app_abstractions(name))
    write(base / f"ModuShop.Modules.{name}.Application/Commands/Create{name}/Create{name}Command.cs", create_command_with_repo(name))
    write(base / f"ModuShop.Modules.{name}.Application/Queries/Get{name}/Get{name}Query.cs", get_query_with_repo(name))
    write(base / f"ModuShop.Modules.{name}.Infrastructure/Persistence/{name}DbContext.cs", module_dbcontext(name, schema))
    write(base / f"ModuShop.Modules.{name}.Infrastructure/Persistence/Configurations/{name}RootConfiguration.cs", entity_config(name, schema))
    write(base / f"ModuShop.Modules.{name}.Infrastructure/Persistence/{name}Persistence.cs", infrastructure_repos(name))
    write(base / f"ModuShop.Modules.{name}.Infrastructure/{name}ModuleDependencyInjection.cs", dependency_injection_full(name, schema))
    write(base / f"ModuShop.Modules.{name}.Presentation/{name}Endpoints.cs", presentation(name))
    patch_infra_csproj(name)
    ensure_framework_refs(name)
    print(f"Generated {name}")


def main() -> None:
    for name in SCHEMA:
        generate_module(name)


if __name__ == "__main__":
    main()
