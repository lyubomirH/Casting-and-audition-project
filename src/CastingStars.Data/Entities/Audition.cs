namespace CastingStars.Data.Entities;

/// <summary>An audition scheduled for an application.</summary>
public class Audition
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public Application? Application { get; set; }
    public DateTime ScheduledOn { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    /// <summary>Organizer's score after the audition (1..10); null until evaluated.</summary>
    public int? Score { get; set; }

    /// <summary>Feedback for the candidate.</summary>
    public string Feedback { get; set; } = string.Empty;
}
