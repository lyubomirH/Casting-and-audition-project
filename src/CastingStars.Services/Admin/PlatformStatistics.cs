namespace CastingStars.Services.Admin;

/// <summary>Обобщени данни за администраторското табло.</summary>
public record PlatformStatistics(
    int Users,
    int Candidates,
    int Organizers,
    int Castings,
    int OpenCastings,
    int Applications,
    int PendingApplications,
    int Auditions,
    int Projects);
