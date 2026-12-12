using System.ComponentModel.DataAnnotations;
using SalonFryzjerski.Models;

namespace SalonFryzjerski.ViewModels;

public class ReservationFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Wybierz usługę")]
    [Display(Name = "Usługa")]
    public int? ServiceId { get; set; }

    [Required(ErrorMessage = "Wybierz termin wizyty")]
    [Display(Name = "Dostępny termin")]
    public int? TimeSlotId { get; set; }

    [StringLength(300, ErrorMessage = "Uwagi mogą mieć maksymalnie 300 znaków")]
    [Display(Name = "Dodatkowe uwagi (opcjonalnie)")]
    public string? Notes { get; set; }

    // Listy do wypełnienia formularza (nie są zapisywane w bazie)
    public List<Service> AvailableServices { get; set; } = new();
    public List<TimeSlot> AvailableTimeSlots { get; set; } = new();
}