using Microsoft.AspNetCore.Identity;

namespace CastingStars.Data.Entities;

/// <summary>
/// A platform user based on ASP.NET Core Identity.
/// Roles are stored in the Identity role tables (see <see cref="Constants.UserRoles"/>),
/// and Popularity measures engagement in the community.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string ProfilePictureUrl { get; set; } = string.Empty;

    /// <summary>Popularity metric (0..100).</summary>
    public int Popularity { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public ICollection<Casting> OrganizedCastings { get; set; } = new List<Casting>();
}
