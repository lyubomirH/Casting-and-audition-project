namespace CastingStars.Tests.Infrastructure;

/// <summary>TimeProvider с фиксиран час – за детерминирани тестове на крайни срокове.</summary>
public class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _now;

    public FixedTimeProvider(DateTime utcNow) => _now = new DateTimeOffset(utcNow, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => _now;
}
