using CastingStars.Data.Entities;

namespace CastingStars.Web.ViewModels.Home;

public class HomeViewModel
{
    public IReadOnlyList<Casting> OpenCastings { get; set; } = Array.Empty<Casting>();
    public IReadOnlyList<ApplicationUser> TopTalents { get; set; } = Array.Empty<ApplicationUser>();
    public IReadOnlyList<Project> LatestProjects { get; set; } = Array.Empty<Project>();
}
