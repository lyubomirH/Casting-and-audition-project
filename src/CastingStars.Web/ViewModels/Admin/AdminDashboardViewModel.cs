using CastingStars.Data.Entities;
using CastingStars.Services.Admin;

namespace CastingStars.Web.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public PlatformStatistics Statistics { get; set; } = null!;
    public IReadOnlyList<Casting> LatestCastings { get; set; } = Array.Empty<Casting>();
    public IReadOnlyList<Project> LatestProjects { get; set; } = Array.Empty<Project>();
}
