using CastingStars.Data.Constants;
using CastingStars.Data;
using CastingStars.Services.Popularity;
using CastingStars.Services.Users;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Admin;

public class AdminService : IAdminService
{
    private readonly CastingStarsDbContext _db;
    private readonly IPopularityService _popularity;
    private readonly TimeProvider _time;

    public AdminService(CastingStarsDbContext db, IPopularityService popularity, TimeProvider time)
    {
        _db = db;
        _popularity = popularity;
        _time = time;
    }

    public async Task<PlatformStatistics> GetStatisticsAsync()
    {
        var now = _time.GetUtcNow().UtcDateTime;
        return new PlatformStatistics(
            Users: await _db.Users.CountAsync(),
            Candidates: await _db.UserIdsInRole(UserRoles.Candidate).CountAsync(),
            Organizers: await _db.UserIdsInRole(UserRoles.Organizer).CountAsync(),
            Castings: await _db.Castings.CountAsync(),
            OpenCastings: await _db.Castings.CountAsync(c => c.Deadline >= now),
            Applications: await _db.Applications.CountAsync(),
            PendingApplications: await _db.Applications.CountAsync(a => a.Status == ApplicationStatuses.Pending),
            Auditions: await _db.Auditions.CountAsync(),
            Projects: await _db.Projects.CountAsync());
    }

    public async Task<int> RecalculateAllPopularityAsync()
    {
        var ids = await _db.Users.Select(u => u.Id).ToListAsync();
        foreach (var id in ids)
        {
            await _popularity.RecalculateAsync(id);
        }
        return ids.Count;
    }
}
