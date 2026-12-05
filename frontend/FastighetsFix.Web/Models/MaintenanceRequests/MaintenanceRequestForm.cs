using System.ComponentModel.DataAnnotations;

namespace FastighetsFix.Web.Models.MaintenanceRequests;

public class MaintenanceRequestForm
{
    [Required(ErrorMessage = "Ange en rubrik.")]
    [StringLength(
        150,
        ErrorMessage = "Rubriken får innehålla högst 150 tecken.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Beskriv problemet.")]
    [StringLength(
        4000,
        ErrorMessage = "Beskrivningen får innehålla högst 4000 tecken.")]
    public string Description { get; set; } = string.Empty;
}