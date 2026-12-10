using CastingStars.Data.Entities;

namespace CastingStars.Web.ViewModels.Profile;

public class ProfileViewModel
{
    public User User { get; set; } = null!;
    public bool IsOwnProfile { get; set; }
    public IReadOnlyList<Project> Projects { get; set; } = Array.Empty<Project>();
}
