using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FastighetsFix.Web.Models.MaintenanceRequests;

namespace FastighetsFix.Web.Services;

public class MaintenanceRequestApiClient
{
    private readonly HttpClient _httpClient;

    public MaintenanceRequestApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MaintenanceRequestItem>?> GetMyRequestsAsync(
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/maintenance-requests");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
                   .ReadFromJsonAsync<List<MaintenanceRequestItem>>(
                       cancellationToken: cancellationToken)
               ?? [];
    }
    
    
    public async Task<CreateMaintenanceRequestOutcome> CreateAsync(
        MaintenanceRequestForm model,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/maintenance-requests");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(model);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return new CreateMaintenanceRequestOutcome
            {
                LoginRequired = true
            };
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problem = await response.Content
                .ReadFromJsonAsync<ValidationErrorResponse>(cancellationToken: cancellationToken);
            var errors = problem?.Errors.Values
                .SelectMany(messages => messages)
                .ToArray() ?? [];

            return new CreateMaintenanceRequestOutcome
            {
                Errors = errors.Length > 0
                    ? errors
                    : ["Kontrollera uppgifterna och försök igen."]
            };
        }

        response.EnsureSuccessStatusCode();
        var createdRequest = await response.Content.ReadFromJsonAsync<MaintenanceRequestItem>(cancellationToken: cancellationToken);
        if (createdRequest is null)
        {
            throw new HttpRequestException(
                "API:et returnerade inget skapat ärende.");
        }
        return new CreateMaintenanceRequestOutcome
        {
            Request = createdRequest
        };
    } 
   
    public async Task<List<MaintenanceRequestItem>?> GetAssignedRequestsAsync(
            string accessToken,
            CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/technician/maintenance-requests");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
                   .ReadFromJsonAsync<List<MaintenanceRequestItem>>(
                       cancellationToken: cancellationToken)
               ?? [];
    }
    
   
    
    public async Task<UpdateRequestStatusOutcome> UpdateStatusAsync(
    int requestId, string status, string? resolution, string accessToken,
    CancellationToken cancellationToken = default)
{
    using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/technician/maintenance-requests/{requestId}/status");
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    request.Content = JsonContent.Create(new { status, resolution });

    using var response = await _httpClient.SendAsync(request, cancellationToken);
    if (response.StatusCode == HttpStatusCode.Unauthorized)
    { 
        return new UpdateRequestStatusOutcome { LoginRequired = true };
    }
    if (response.StatusCode == HttpStatusCode.NotFound)
    {
        return new UpdateRequestStatusOutcome
        {
            Errors = ["Ärendet kunde inte hittas bland dina tilldelade ärenden. " + "Ladda om sidan."]
        };
    }
    if (response.StatusCode == HttpStatusCode.BadRequest)
    {
        var problem = await response.Content.ReadFromJsonAsync<ValidationErrorResponse>(cancellationToken: cancellationToken);
        var errors = problem?.Errors.Values.SelectMany(messages => messages).ToArray() ?? [];
        return new UpdateRequestStatusOutcome { Errors = errors.Length > 0 ? errors : ["Statusen kunde inte ändras. Ladda om sidan."] };
    }

    response.EnsureSuccessStatusCode();
    var updatedRequest = await response.Content.ReadFromJsonAsync<MaintenanceRequestItem>(cancellationToken: cancellationToken);
    if (updatedRequest is null)
    {
        throw new HttpRequestException("API:et returnerade inget uppdaterat ärende.");
    }
    return new UpdateRequestStatusOutcome { Request = updatedRequest };
}
    
    
    private sealed class ValidationErrorResponse
    {
        public Dictionary<string, string[]> Errors { get; set; } = new();
    }
}