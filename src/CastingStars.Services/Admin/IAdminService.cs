namespace CastingStars.Services.Admin;

public interface IAdminService
{
    Task<PlatformStatistics> GetStatisticsAsync();

    /// <summary>Преизчислява Popularity на всички потребители. Връща броя обработени.</summary>
    Task<int> RecalculateAllPopularityAsync();
}
