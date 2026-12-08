using System.ComponentModel.DataAnnotations;
using CastingStars.Data.Constants;

namespace CastingStars.Web.ViewModels.Account;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Името трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име и фамилия")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл.")]
    [StringLength(200)]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете парола.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Паролата трябва да е поне {2} символа.")]
    [DataType(DataType.Password)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Повторете паролата.")]
    [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    [DataType(DataType.Password)]
    [Display(Name = "Повтори паролата")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Регистрирам се като")]
    public string Role { get; set; } = UserRoles.Candidate;
}
