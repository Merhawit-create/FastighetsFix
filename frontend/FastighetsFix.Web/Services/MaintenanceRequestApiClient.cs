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
}