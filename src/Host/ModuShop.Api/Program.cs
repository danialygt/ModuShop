using System.Threading.RateLimiting;
using ModuShop.Api.Middleware;
using ModuShop.Bootstrapper;
using ModuShop.Modules.Identity.Infrastructure.Auth;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/modushop-.log", rollingInterval: RollingInterval.Day));

    builder.Services.AddModuShop(builder.Configuration);

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("frontend", policy =>
            policy.WithOrigins(
                    builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
                    ?? ["http://localhost:5173", "http://127.0.0.1:5173"])
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials());
    });

    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 120,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));
    });

    builder.Services.AddProblemDetails();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    await app.InitializeDevelopmentDatabasesAsync();
    await IdentitySeeder.SeedAsync(app.Services);
    await app.SeedDemoCatalogAsync();

    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseSerilogRequestLogging();
    app.UseSwagger();
    app.MapScalarApiReference(options => options.WithTitle("ModuShop API"));

    app.UseCors("frontend");
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseModuShopJobs();
    app.MapHealthChecks("/health");
    app.MapModuShopEndpoints();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ModuShop host terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
