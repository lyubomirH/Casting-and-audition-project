namespace CastingStars.Services.Popularity;

public interface IPopularityService
{
    /// <summary>Преизчислява и записва Popularity на потребителя. Връща новата стойност.</summary>
    Task<int> RecalculateAsync(string userId);
}
