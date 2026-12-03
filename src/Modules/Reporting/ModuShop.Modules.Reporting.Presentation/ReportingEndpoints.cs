using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModuShop.BuildingBlocks.Contracts.ModuleApis;

namespace ModuShop.Modules.Reporting.Presentation;

public static class ReportingEndpoints
{
    public static IEndpointRouteBuilder MapReportingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reporting").WithTags("Reporting");

        group.MapGet("/daily-sales", async (DateOnly day, string currency, IReportingModuleApi api) =>
        {
            var result = await api.GetDailySalesAsync(day, currency);
            if (result.IsFailure)
                return Results.BadRequest(new { error = result.ErrorCode, message = result.ErrorMessage });

            return result.Value is null
                ? Results.NotFound(new { error = "reporting.not_found", message = "No sales snapshot for that day." })
                : Results.Ok(result.Value);
        });

        return app;
    }
}
