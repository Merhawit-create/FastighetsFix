namespace FastighetsFix.Application.MaintenanceRequests.Dtos;

public class UpdateMaintenanceRequestStatusResult
{
    public bool Found { get; init; } = true;

    public MaintenanceRequestResponse? Request { get; init; }

    public string[] Errors { get; init; } = [];

    public bool Succeeded => Request is not null;
}