using System.ComponentModel.DataAnnotations;

namespace SalonFryzjerski.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Podaj imię")]
    [StringLength(50, ErrorMessage = "Imię może mieć maksymalnie 50 znaków")]
    [Display(Name = "Imię")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Podaj nazwisko")]
    [StringLength(50, ErrorMessage = "Nazwisko może mieć maksymalnie 50 znaków")]
    [Display(Name = "Nazwisko")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Podaj adres e-mail")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail")]
    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć co najmniej 6 znaków")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Potwierdź hasło")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Hasła muszą być identyczne")]
    [Display(Name = "Potwierdź hasło")]
    public string ConfirmPassword { get; set; } = "";
}