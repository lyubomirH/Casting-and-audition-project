using CastingStars.Data.Entities;

namespace CastingStars.Web.ViewModels.Castings;

public class CastingListViewModel
{
    public string? Search { get; set; }
    public bool OnlyOpen { get; set; } = true;
    public IReadOnlyList<Casting> Castings { get; set; } = Array.Empty<Casting>();
}
