using CastingStars.Data.Constants;
using CastingStars.Data;
using CastingStars.Services.Users;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Popularity;

public class PopularityService : IPopularityService
{
    private readonly CastingStarsDbContext _db;

    public PopularityService(CastingStarsDbContext db) => _db = db;

    public async Task<int> RecalculateAsync(string userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return 0;

        var stats = new PopularityStats(
            Projects: await _db.Projects.CountAsync(p => p.OwnerId == userId),
            Applications: await _db.Applications.CountAsync(a => a.CandidateId == userId),
            ApprovedApplications: await _db.Applications.CountAsync(a =>
                a.CandidateId == userId && a.Status == ApplicationStatuses.Approved),
            AverageAuditionScore: await _db.Auditions
                .Where(a => a.Application!.CandidateId == userId && a.Score != null)
                .AverageAsync(a => (double?)a.Score),
            OrganizedCastings: await _db.Castings.CountAsync(c => c.OrganizerId == userId),
            ReceivedApplications: await _db.Applications.CountAsync(a => a.Casting!.OrganizerId == userId));

        var role = await _db.GetRoleAsync(userId) ?? string.Empty;
        user.Popularity = PopularityCalculator.Calculate(role, stats);
        await _db.SaveChangesAsync();
        return user.Popularity;
    }
}
