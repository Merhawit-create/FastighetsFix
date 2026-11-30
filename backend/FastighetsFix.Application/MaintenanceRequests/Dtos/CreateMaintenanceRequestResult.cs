namespace FastighetsFix.Application.MaintenanceRequests.Dtos;

public class CreateMaintenanceRequestResult
{
    public MaintenanceRequestResponse? Request { get; init; }

    public string[] Errors { get; init; } = [];

    public bool Succeeded => Request is not null;
}