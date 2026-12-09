using System.ComponentModel.DataAnnotations;

namespace FastighetsFix.Application.MaintenanceRequests.Dtos;

public class UpdateMaintenanceRequestStatus
{
    [Required(ErrorMessage = "Ange en status.")]
    public string Status { get; set; } = string.Empty;

    [StringLength(4000, ErrorMessage = "Åtgärdsbeskrivningen får innehålla högst 4000 tecken.")]
    public string? Resolution { get; set; }
}