using FastighetsFix.Application.MaintenanceRequests.Dtos;

namespace FastighetsFix.Application.MaintenanceRequests;

public interface ITechnicianRequestService
{
    Task<List<MaintenanceRequestResponse>> GetAssignedRequestsAsync(string technicianId, CancellationToken cancellationToken = default);
    Task<UpdateMaintenanceRequestStatusResult> UpdateStatusAsync(int requestId, string technicianId, UpdateMaintenanceRequestStatus request, CancellationToken cancellationToken = default);
    
}