namespace FastighetsFix.Web.Models.MaintenanceRequests;

public class UpdateRequestStatusOutcome
{
    public MaintenanceRequestItem? Request { get; init; }

    public bool LoginRequired { get; init; }

    public string[] Errors { get; init; } = [];

    public bool Succeeded => Request is not null;
}