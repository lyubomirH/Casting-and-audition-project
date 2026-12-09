using System.ComponentModel.DataAnnotations;
using CastingStars.Data.Entities;
using CastingStars.Services.Models;

namespace CastingStars.Web.ViewModels.Castings;

public class CastingFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Въведете заглавие.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Заглавието трябва да е между {2} и {1} символа.")]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете описание.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "Описанието трябва да е между {2} и {1} символа.")]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Изисквания към кандидатите")]
    public string? Requirements { get; set; }

    [StringLength(150)]
    [Display(Name = "Място")]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Изберете краен срок.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Краен срок за кандидатстване")]
    public DateTime Deadline { get; set; } = DateTime.Now.Date.AddDays(14).AddHours(18);

    public CastingInput ToInput() =>
        new(Title, Description, Requirements ?? string.Empty, Location ?? string.Empty, Deadline);

    public static CastingFormViewModel FromEntity(Casting casting) => new()
    {
        Id = casting.Id,
        Title = casting.Title,
        Description = casting.Description,
        Requirements = casting.Requirements,
        Location = casting.Location,
        Deadline = casting.Deadline.ToLocalTime()
    };
}
