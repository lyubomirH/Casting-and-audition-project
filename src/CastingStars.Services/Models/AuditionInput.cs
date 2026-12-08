namespace CastingStars.Services.Models;

/// <summary>Данни за насрочване на прослушване.</summary>
public record AuditionInput(DateTime ScheduledOn, string Location, string Notes);
