using CastingStars.Data.Entities;

namespace CastingStars.Data.Entities;

/// <summary>A creative project published by a user.</summary>
public class Project
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string MediaUrl { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}