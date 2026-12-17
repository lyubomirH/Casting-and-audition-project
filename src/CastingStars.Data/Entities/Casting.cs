using CastingStars.Data.Entities;

namespace CastingStars.Data.Entities;

/// <summary>A casting call published by an organizer.</summary>
public class Casting
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public string OrganizerId { get; set; } = string.Empty;
    public ApplicationUser? Organizer { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public ICollection<Application> Applications { get; set; } = new List<Application>();

    /// <summary>The casting accepts applications until its deadline has passed.</summary>
    public bool IsOpen(DateTime utcNow) => Deadline >= utcNow;
}
