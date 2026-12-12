using System.ComponentModel.DataAnnotations;

namespace SalonFryzjerski.Models;

public class Service
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Podaj nazwę usługi")]
    [StringLength(100, ErrorMessage = "Nazwa może mieć maksymalnie 100 znaków")]
    [Display(Name = "Nazwa usługi")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Podaj opis usługi")]
    [StringLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków")]
    [Display(Name = "Opis")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Podaj cenę usługi")]
    [Range(1, 5000, ErrorMessage = "Cena musi wynosić od 1 do 5000 zł")]
    [Display(Name = "Cena (zł)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Podaj czas trwania")]
    [Range(10, 360, ErrorMessage = "Czas trwania musi wynosić od 10 do 360 minut")]
    [Display(Name = "Czas trwania (min)")]
    public int DurationMinutes { get; set; } = 45;
    
    // Relacja 1:N - jedna usługa może być zarezerwowana wiele razy
    public List<Reservation> Reservations { get; set; } = new();
}