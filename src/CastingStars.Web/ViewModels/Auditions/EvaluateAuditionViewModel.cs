using System.ComponentModel.DataAnnotations;

namespace CastingStars.Web.ViewModels.Auditions;

public class EvaluateAuditionViewModel
{
    public int Id { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string CastingTitle { get; set; } = string.Empty;
    public DateTime ScheduledOn { get; set; }

    [Required(ErrorMessage = "Поставете оценка.")]
    [Range(1, 10, ErrorMessage = "Оценката трябва да е между {1} и {2}.")]
    [Display(Name = "Оценка (1–10)")]
    public int? Score { get; set; }

    [StringLength(2000)]
    [Display(Name = "Обратна връзка")]
    public string? Feedback { get; set; }
}
