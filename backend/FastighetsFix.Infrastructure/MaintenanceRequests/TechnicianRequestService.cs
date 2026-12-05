using FastighetsFix.Application.MaintenanceRequests;
using FastighetsFix.Application.MaintenanceRequests.Dtos;
using FastighetsFix.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FastighetsFix.Infrastructure.MaintenanceRequests;

public class TechnicianRequestService : ITechnicianRequestService
{
    private readonly ApplicationDbContext _db;

    public TechnicianRequestService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<MaintenanceRequestResponse>> GetAssignedRequestsAsync(
            string technicianId,
            CancellationToken cancellationToken = default)
    {
        var requests = await _db.MaintenanceRequests
            .AsNoTracking()
            .Where(request =>
                request.AssignedTechnicianId == technicianId)
            .OrderByDescending(request => request.CreatedAt)
            .ThenByDescending(request => request.Id)
            .Select(request => new
            {
                request.Id,
                request.Title,
                request.Description,
                request.Status,
                request.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return requests .Select(request => new MaintenanceRequestResponse
            {
                Id = request.Id,
                Title = request.Title,
                Description = request.Description,
                Status = request.Status.ToString(),
                CreatedAt = request.CreatedAt
            })
            .ToList();
    }
}