using CastingStars.Data.Entities;

namespace CastingStars.Data.Entities;

/// <summary>A candidate's application for a casting.</summary>
public class Application
{
    public int Id { get; set; }
    public int CastingId { get; set; }
    public Casting? Casting { get; set; }
    public string CandidateId { get; set; } = string.Empty;
    public ApplicationUser? Candidate { get; set; }
    public string CoverLetter { get; set; } = string.Empty;
    public string Status { get; set; } = Constants.ApplicationStatuses.Pending;
    public DateTime AppliedOn { get; set; } = DateTime.UtcNow;
    public Audition? Audition { get; set; }
}
