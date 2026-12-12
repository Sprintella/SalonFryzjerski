using System.ComponentModel.DataAnnotations;

namespace SalonFryzjerski.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Podaj adres e-mail")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail")]
    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Podaj hasło")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = "";

    [Display(Name = "Zapamiętaj mnie")]
    public bool RememberMe { get; set; }
}