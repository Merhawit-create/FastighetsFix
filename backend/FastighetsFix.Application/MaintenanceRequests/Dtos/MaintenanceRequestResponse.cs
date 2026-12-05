namespace FastighetsFix.Application.MaintenanceRequests.Dtos;

public class MaintenanceRequestResponse
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }
}