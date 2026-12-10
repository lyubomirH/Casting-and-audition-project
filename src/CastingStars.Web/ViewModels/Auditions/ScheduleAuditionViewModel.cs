using System.ComponentModel.DataAnnotations;
using CastingStars.Services.Models;

namespace CastingStars.Web.ViewModels.Auditions;

public class ScheduleAuditionViewModel
{
    public int ApplicationId { get; set; }
    public int CastingId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string CastingTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Изберете дата и час.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Дата и час")]
    public DateTime ScheduledOn { get; set; } = DateTime.Now.Date.AddDays(7).AddHours(10);

    [Required(ErrorMessage = "Въведете място.")]
    [StringLength(200)]
    [Display(Name = "Място")]
    public string Location { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Бележки към кандидата")]
    public string? Notes { get; set; }

    public AuditionInput ToInput() => new(ScheduledOn, Location, Notes ?? string.Empty);
}
