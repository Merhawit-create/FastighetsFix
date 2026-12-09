using FastighetsFix.Application.MaintenanceRequests;
using FastighetsFix.Application.MaintenanceRequests.Dtos;
using FastighetsFix.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using FastighetsFix.Domain.Entities;
using FastighetsFix.Domain.Enums;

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
    
    public async Task<UpdateMaintenanceRequestStatusResult> UpdateStatusAsync(
        int requestId, string technicianId, UpdateMaintenanceRequestStatus request,
        CancellationToken cancellationToken = default)
{
    request.Status = request.Status?.Trim() ?? "";
    request.Resolution = request.Resolution?.Trim();
    // Kontrollera DTO:ns regler.
    var validationResults = new List<ValidationResult>();
    var isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, validateAllProperties: true);
    if (!isValid)
    {
        return new UpdateMaintenanceRequestStatusResult
        {
            Errors = validationResults.Select(result => result.ErrorMessage ?? "Ogiltigt värde.").ToArray()
        };
    }
    // Tillåt bara dessa två målstatusar.
    RequestStatus newStatus;
    switch (request.Status)
    {
        case "InProgress":
            newStatus = RequestStatus.InProgress;
            break;

        case "Closed":
            newStatus = RequestStatus.Closed;
            break;

        default:
            return new UpdateMaintenanceRequestStatusResult
            {
                Errors = ["Välj Pågående eller Avslutad."]
            };
    }
    // Hämta bara ett ärende som tillhör denna tekniker.
    var entity = await _db.MaintenanceRequests
        .SingleOrDefaultAsync(x => x.Id == requestId && x.AssignedTechnicianId == technicianId, cancellationToken);
    if (entity is null)
    {
        return new UpdateMaintenanceRequestStatusResult
        {
            Found = false
        };
    }
    // Tillåt bara Tilldelad → Pågående → Avslutad.
    var allowedTransition = (entity.Status == RequestStatus.Assigned
                             && newStatus == RequestStatus.InProgress) ||
                            (entity.Status == RequestStatus.InProgress
                             && newStatus == RequestStatus.Closed);
    if (!allowedTransition)
    {
        return new UpdateMaintenanceRequestStatusResult
        {
            Errors =
            [
                "Ärendet måste gå från Tilldelad till Pågående "
                + "och därefter till Avslutad."
            ]
        };
    }
    if (newStatus == RequestStatus.Closed && string.IsNullOrWhiteSpace(request.Resolution))
    {
        return new UpdateMaintenanceRequestStatusResult
        {
            Errors =
            [
                "Beskriv vad som åtgärdades innan du avslutar ärendet."
            ]
        };
    }

    var previousStatus = entity.Status;
    var now = DateTimeOffset.UtcNow;
    entity.Status = newStatus;
    if (newStatus == RequestStatus.Closed)
    {
        entity.Resolution = request.Resolution;
        entity.ClosedAt = now;
    }
    // Spara vem som ändrade status, från vad och till vad.
    _db.StatusHistoryEntries.Add(new StatusHistory
    {
        RequestId = entity.Id,
        ChangedById = technicianId,
        FromStatus = previousStatus,
        ToStatus = newStatus,
        ChangedAt = now
    });

    await _db.SaveChangesAsync(cancellationToken);

    return new UpdateMaintenanceRequestStatusResult
    {
        Request = new MaintenanceRequestResponse
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Status = entity.Status.ToString(),
            CreatedAt = entity.CreatedAt
        }
    };
}
    
}