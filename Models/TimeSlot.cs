using System.ComponentModel.DataAnnotations;

namespace SalonFryzjerski.Models;

public class TimeSlot
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Wybierz datę i godzinę terminu")]
    [Display(Name = "Data i godzina")]
    public DateTime StartTime { get; set; }

    [Display(Name = "Dostępny")]
    public bool IsAvailable { get; set; } = true;

    public List<Reservation> Reservations { get; set; } = new();
}