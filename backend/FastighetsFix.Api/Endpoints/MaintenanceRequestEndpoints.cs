using System.Security.Claims;
using FastighetsFix.Application.MaintenanceRequests;
using FastighetsFix.Application.MaintenanceRequests.Dtos;
using FastighetsFix.Infrastructure.Identity;


namespace FastighetsFix.Api.Endpoints;

public static class MaintenanceRequestEndpoints
{
    public static IEndpointRouteBuilder MapMaintenanceRequestEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/maintenance-requests", CreateAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Tenant))
            .WithName("CreateMaintenanceRequest")
            .WithTags("Maintenance Requests");

        endpoints.MapGet("/api/maintenance-requests", GetMyRequestsAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Tenant))
            .WithName("GetMyMaintenanceRequests")
            .WithTags("Maintenance Requests");
        
        endpoints.MapPatch("/api/technician/maintenance-requests/{id:int}/status", UpdateStatusAsync)
            .RequireAuthorization(policy => policy.RequireRole(AppRoles.Technician))
            .WithName("UpdateTechnicianRequestStatus")
            .WithTags("Technician");
        
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(
        CreateMaintenanceRequest request,
        ClaimsPrincipal principal,
        IMaintenanceRequestService service,
        CancellationToken cancellationToken)
    {
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Results.Unauthorized();
        }
        var result = await service.CreateAsync(userId, request, cancellationToken);
        if (!result.Succeeded)
        {
            return Results.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    ["MaintenanceRequest"] = result.Errors
                });
        }
        return Results.Json(result.Request, statusCode: StatusCodes.Status201Created);
    }
    
    private static async Task<IResult> GetMyRequestsAsync(
        ClaimsPrincipal principal,
        IMaintenanceRequestService service,
        CancellationToken cancellationToken)
    {
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Results.Unauthorized();
        }
        var requests = await service.GetMyRequestsAsync(userId, cancellationToken);
        return Results.Ok(requests);
    }
    
    private static async Task<IResult> UpdateStatusAsync(
        int id, UpdateMaintenanceRequestStatus request,
        ClaimsPrincipal principal,
        ITechnicianRequestService service,
        CancellationToken cancellationToken)
    {
        var technicianId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(technicianId))
        {
            return Results.Unauthorized();
        }
        var result = await service.UpdateStatusAsync(id, technicianId, request, cancellationToken);
        if (!result.Found)
        {
            return Results.NotFound();
        }
        if (!result.Succeeded)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["MaintenanceRequest"] = result.Errors
                });
        }
        return Results.Ok(result.Request);
    } 
}