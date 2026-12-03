namespace CastingStars.Data.Entities;

/// <summary>Насрочено прослушване по кандидатура.</summary>
public class Audition
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public Application? Application { get; set; }
    public DateTime ScheduledOn { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    /// <summary>Оценка от организатора след прослушването (1..10), null ако още не е оценено.</summary>
    public int? Score { get; set; }

    /// <summary>Обратна връзка към кандидата.</summary>
    public string Feedback { get; set; } = string.Empty;
}
