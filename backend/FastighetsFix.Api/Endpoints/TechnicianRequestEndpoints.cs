using System.Security.Claims;
using FastighetsFix.Application.MaintenanceRequests;
using FastighetsFix.Infrastructure.Identity;

namespace FastighetsFix.Api.Endpoints;

public static class TechnicianRequestEndpoints
{
    public static IEndpointRouteBuilder MapTechnicianRequestEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/technician/maintenance-requests", GetAssignedRequestsAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Technician))
            .WithName("GetTechnicianMaintenanceRequests")
            .WithTags("Technician");

        return endpoints;
    }

    private static async Task<IResult> GetAssignedRequestsAsync(
        ClaimsPrincipal principal,
        ITechnicianRequestService service,
        CancellationToken cancellationToken)
    {
        var technicianId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(technicianId))
        {
            return Results.Unauthorized();
        }

        var requests = await service.GetAssignedRequestsAsync(technicianId, cancellationToken);
        return Results.Ok(requests);
    }
}