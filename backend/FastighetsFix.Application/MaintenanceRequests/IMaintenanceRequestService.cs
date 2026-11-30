using FastighetsFix.Application.MaintenanceRequests.Dtos;

namespace FastighetsFix.Application.MaintenanceRequests;

public interface IMaintenanceRequestService
{
    Task<CreateMaintenanceRequestResult> CreateAsync(
        string userId,
        CreateMaintenanceRequest request,
        CancellationToken cancellationToken = default);
}