using System.ComponentModel.DataAnnotations;

namespace CastingStars.Web.ViewModels.Applications;

public class ApplyViewModel
{
    public int CastingId { get; set; }
    public string CastingTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Напишете кратко мотивационно писмо.")]
    [StringLength(2000, MinimumLength = 20, ErrorMessage = "Писмото трябва да е между {2} и {1} символа.")]
    [Display(Name = "Мотивационно писмо")]
    public string CoverLetter { get; set; } = string.Empty;
}
