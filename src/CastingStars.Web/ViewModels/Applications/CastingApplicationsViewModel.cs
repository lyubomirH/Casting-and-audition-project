using CastingStars.Data.Entities;

namespace CastingStars.Web.ViewModels.Applications;

/// <summary>Кандидатурите по даден кастинг (изглед за организатора).</summary>
public class CastingApplicationsViewModel
{
    public Casting Casting { get; set; } = null!;
    public IReadOnlyList<Application> Applications { get; set; } = Array.Empty<Application>();
}
