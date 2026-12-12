using System.ComponentModel.DataAnnotations;

namespace SalonFryzjerski.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Data wizyty")]
    public DateTime Date { get; set; }

    // Klucz obcy do użytkownika (Identity)
    [Required]
    public string UserId { get; set; } = "";
    public AppUser? User { get; set; }

    // Klucz obcy do usługi
    [Required(ErrorMessage = "Wybierz usługę")]
    [Display(Name = "Usługa")]
    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    // Klucz obcy do terminu z grafiku
    [Display(Name = "Termin")]
    public int? TimeSlotId { get; set; }
    public TimeSlot? TimeSlot { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Status")]
    public string Status { get; set; } = ReservationStatus.Pending;

    [StringLength(300, ErrorMessage = "Uwagi mogą mieć maksymalnie 300 znaków")]
    [Display(Name = "Dodatkowe uwagi")]
    public string? Notes { get; set; }
}