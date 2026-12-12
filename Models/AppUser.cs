using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SalonFryzjerski.Models;

public class AppUser : IdentityUser
{
    [Required(ErrorMessage = "Podaj imię")]
    [StringLength(50)]
    [Display(Name = "Imię")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Podaj nazwisko")]
    [StringLength(50)]
    [Display(Name = "Nazwisko")]
    public string LastName { get; set; } = "";

    // Właściwość pomocnicza tylko do wyświetlania (nie tworzy kolumny w bazie danych)
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";

    // Relacja 1:N - jeden użytkownik może mieć wiele rezerwacji
    public List<Reservation> Reservations { get; set; } = new();
}