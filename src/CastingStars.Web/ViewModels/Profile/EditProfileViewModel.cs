using System.ComponentModel.DataAnnotations;

namespace CastingStars.Web.ViewModels.Profile;

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Името трябва да е между {2} и {1} символа.")]
    [Display(Name = "Име и фамилия")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "За мен")]
    public string? Bio { get; set; }

    [Url(ErrorMessage = "Въведете валиден адрес (https://…).")]
    [StringLength(500)]
    [Display(Name = "Линк към профилна снимка")]
    public string? ProfilePictureUrl { get; set; }
}
