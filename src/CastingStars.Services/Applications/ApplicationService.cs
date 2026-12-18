using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Data;
using CastingStars.Services.Common;
using CastingStars.Services.Popularity;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Applications;

public class ApplicationService : IApplicationService
{
    private readonly CastingStarsDbContext _db;
    private readonly IPopularityService _popularity;
    private readonly TimeProvider _time;

    public ApplicationService(CastingStarsDbContext db, IPopularityService popularity, TimeProvider time)
    {
        _db = db;
        _popularity = popularity;
        _time = time;
    }

    public async Task<ServiceResult<Application>> ApplyAsync(int castingId, string candidateId, string coverLetter)
    {
        var casting = await _db.Castings.FindAsync(castingId);
        if (casting is null) return ServiceResult<Application>.Failure("Кастингът не е намерен.");

        var now = _time.GetUtcNow().UtcDateTime;
        if (!casting.IsOpen(now)) return ServiceResult<Application>.Failure("Крайният срок за кандидатстване е изтекъл.");
        if (casting.OrganizerId == candidateId)
            return ServiceResult<Application>.Failure("Не можете да кандидатствате по собствен кастинг.");

        if (await _db.Applications.AnyAsync(a => a.CastingId == castingId && a.CandidateId == candidateId))
            return ServiceResult<Application>.Failure("Вече сте кандидатствали по този кастинг.");

        var application = new Application
        {
            CastingId = castingId,
            CandidateId = candidateId,
            CoverLetter = coverLetter?.Trim() ?? string.Empty,
            Status = ApplicationStatuses.Pending,
            AppliedOn = now
        };

        _db.Applications.Add(application);
        await _db.SaveChangesAsync();

        await _popularity.RecalculateAsync(candidateId);
        await _popularity.RecalculateAsync(casting.OrganizerId);

        return ServiceResult<Application>.Success(application);
    }

    public async Task<IReadOnlyList<Application>> GetByCandidateAsync(string candidateId) =>
        await _db.Applications
            .AsNoTracking()
            .Include(a => a.Casting)
            .Include(a => a.Audition)
            .Where(a => a.CandidateId == candidateId)
            .OrderByDescending(a => a.AppliedOn)
            .ToListAsync();

    public async Task<ServiceResult<IReadOnlyList<Application>>> GetByCastingAsync(int castingId, string userId, bool isAdmin)
    {
        var casting = await _db.Castings.AsNoTracking().FirstOrDefaultAsync(c => c.Id == castingId);
        if (casting is null) return ServiceResult<IReadOnlyList<Application>>.Failure("Кастингът не е намерен.");
        if (!isAdmin && casting.OrganizerId != userId)
            return ServiceResult<IReadOnlyList<Application>>.Failure("Нямате достъп до кандидатурите по този кастинг.");

        var list = await _db.Applications
            .AsNoTracking()
            .Include(a => a.Candidate)
            .Include(a => a.Audition)
            .Where(a => a.CastingId == castingId)
            .OrderByDescending(a => a.Candidate!.Popularity)
            .ThenBy(a => a.AppliedOn)
            .ToListAsync();

        return ServiceResult<IReadOnlyList<Application>>.Success(list);
    }

    public Task<Application?> GetByIdAsync(int id) =>
        _db.Applications
            .AsNoTracking()
            .Include(a => a.Casting)
            .Include(a => a.Candidate)
            .Include(a => a.Audition)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<ServiceResult> ChangeStatusAsync(int applicationId, string userId, bool isAdmin, string status)
    {
        if (!ApplicationStatuses.All.Contains(status)) return ServiceResult.Failure("Невалиден статус.");

        var application = await _db.Applications
            .Include(a => a.Casting)
            .FirstOrDefaultAsync(a => a.Id == applicationId);
        if (application is null) return ServiceResult.Failure("Кандидатурата не е намерена.");
        if (!isAdmin && application.Casting!.OrganizerId != userId)
            return ServiceResult.Failure("Нямате права да променяте тази кандидатура.");

        application.Status = status;
        await _db.SaveChangesAsync();

        await _popularity.RecalculateAsync(application.CandidateId);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> WithdrawAsync(int applicationId, string candidateId)
    {
        var application = await _db.Applications
            .Include(a => a.Casting)
            .FirstOrDefaultAsync(a => a.Id == applicationId);
        if (application is null) return ServiceResult.Failure("Кандидатурата не е намерена.");
        if (application.CandidateId != candidateId) return ServiceResult.Failure("Това не е ваша кандидатура.");
        if (application.Status != ApplicationStatuses.Pending)
            return ServiceResult.Failure("Може да оттеглите само кандидатура, която очаква решение.");

        var organizerId = application.Casting!.OrganizerId;
        _db.Applications.Remove(application);
        await _db.SaveChangesAsync();

        await _popularity.RecalculateAsync(candidateId);
        await _popularity.RecalculateAsync(organizerId);
        return ServiceResult.Success();
    }
}
