using System.ComponentModel.DataAnnotations;
using FastighetsFix.Application.MaintenanceRequests;
using FastighetsFix.Application.MaintenanceRequests.Dtos;
using FastighetsFix.Domain.Entities;
using FastighetsFix.Infrastructure.Identity;
using FastighetsFix.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace FastighetsFix.Infrastructure.MaintenanceRequests;

public class MaintenanceRequestService : IMaintenanceRequestService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public MaintenanceRequestService(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<CreateMaintenanceRequestResult> CreateAsync(string userId, CreateMaintenanceRequest request, CancellationToken cancellationToken = default)
    {
        // 1. Ta bort onödiga mellanslag runt texten.
        request.Title = request.Title?.Trim() ?? "";
        request.Description = request.Description?.Trim() ?? "";

        // 2. Kontrollera reglerna i DTO:n.
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            validationResults,
            validateAllProperties: true);

        if (!isValid)
        {
            return new CreateMaintenanceRequestResult
            {
                Errors = validationResults
                    .Select(result =>
                        result.ErrorMessage ?? "Ogiltigt värde.")
                    .ToArray()
            };
        }

        // 3. Hämta den inloggade användarens konto.
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return new CreateMaintenanceRequestResult
            {
                Errors = ["Användarkontot kunde inte hittas."]
            };
        }
        // 4. Kontrollera att användaren har en lägenhet.
        if (user.ApartmentId is not int apartmentId)
        {
            return new CreateMaintenanceRequestResult
            {
                Errors =
                [
                    "Ditt konto är inte kopplat till en lägenhet. "
                    + "Kontakta fastighetsansvarig."
                ]
            };
        }
        // 5. Skapa databasobjektet.
        var maintenanceRequest = new MaintenanceRequest
        {
            Title = request.Title,
            Description = request.Description,
            CreatedById = user.Id,
            ApartmentId = apartmentId,
            CreatedAt = DateTimeOffset.UtcNow
        };
        // 6. Spara ärendet i databasen.
        _db.MaintenanceRequests.Add(maintenanceRequest);
        await _db.SaveChangesAsync(cancellationToken);
        // 7. Returnera informationen som API:et får skicka tillbaka.
        return new CreateMaintenanceRequestResult
        {
            Request = new MaintenanceRequestResponse
            {
                Id = maintenanceRequest.Id,
                Title = maintenanceRequest.Title,
                Description = maintenanceRequest.Description,
                Status = maintenanceRequest.Status.ToString(),
                CreatedAt = maintenanceRequest.CreatedAt
            }
        };
    }
    
    
    
    
    public async Task<List<MaintenanceRequestResponse>> GetMyRequestsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var requests = await _db.MaintenanceRequests
            .AsNoTracking()
            .Where(request => request.CreatedById == userId)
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

        return requests
            .Select(request => new MaintenanceRequestResponse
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