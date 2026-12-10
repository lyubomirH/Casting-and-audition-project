using System.ComponentModel.DataAnnotations;
using CastingStars.Data.Entities;
using CastingStars.Services.Models;

namespace CastingStars.Web.ViewModels.Projects;

public class ProjectFormViewModel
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

    [Url(ErrorMessage = "Въведете валиден адрес (https://…).")]
    [StringLength(500)]
    [Display(Name = "Линк към видео/снимки")]
    public string? MediaUrl { get; set; }

    public ProjectInput ToInput() => new(Title, Description, MediaUrl ?? string.Empty);

    public static ProjectFormViewModel FromEntity(Project p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        Description = p.Description,
        MediaUrl = p.MediaUrl
    };
}
