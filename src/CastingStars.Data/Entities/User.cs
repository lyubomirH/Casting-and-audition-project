namespace CastingStars.Data.Entities;

/// <summary>
/// A platform user. The role determines access,
/// and Popularity measures engagement in the community.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Constants.UserRoles.Candidate;
    public string Bio { get; set; } = string.Empty;
    public string ProfilePictureUrl { get; set; } = string.Empty;

    /// <summary>Popularity metric (0..100).</summary>
    public int Popularity { get; set; } = 0;

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public ICollection<Casting> OrganizedCastings { get; set; } = new List<Casting>();
}