using CastingStars.Data.Entities;

namespace CastingStars.Web.ViewModels.Profile;

public class ProfileViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public string Role { get; set; } = string.Empty;
    public bool IsOwnProfile { get; set; }
    public IReadOnlyList<Project> Projects { get; set; } = Array.Empty<Project>();
}
