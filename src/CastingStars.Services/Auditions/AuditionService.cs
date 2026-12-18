using CastingStars.Data.Constants;
using CastingStars.Data.Entities;
using CastingStars.Data;
using CastingStars.Services.Common;
using CastingStars.Services.Models;
using CastingStars.Services.Popularity;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Auditions;

public class AuditionService : IAuditionService
{
    public const int MinScore = 1;
    public const int MaxScore = 10;

    private readonly CastingStarsDbContext _db;
    private readonly IPopularityService _popularity;
    private readonly TimeProvider _time;

    public AuditionService(CastingStarsDbContext db, IPopularityService popularity, TimeProvider time)
    {
        _db = db;
        _popularity = popularity;
        _time = time;
    }

    public async Task<ServiceResult<Audition>> ScheduleAsync(int applicationId, string userId, bool isAdmin, AuditionInput input)
    {
        var application = await _db.Applications
            .Include(a => a.Casting)
            .Include(a => a.Audition)
            .FirstOrDefaultAsync(a => a.Id == applicationId);
        if (application is null) return ServiceResult<Audition>.Failure("Кандидатурата не е намерена.");
        if (!isAdmin && application.Casting!.OrganizerId != userId)
            return ServiceResult<Audition>.Failure("Нямате права да насрочвате прослушване по тази кандидатура.");
        if (application.Status != ApplicationStatuses.Approved)
            return ServiceResult<Audition>.Failure("Прослушване се насрочва само за одобрена кандидатура.");
        if (application.Audition is not null)
            return ServiceResult<Audition>.Failure("Вече има насрочено прослушване по тази кандидатура.");
        if (string.IsNullOrWhiteSpace(input.Location))
            return ServiceResult<Audition>.Failure("Мястото е задължително.");
        if (input.ScheduledOn.ToUniversalTime() <= _time.GetUtcNow().UtcDateTime)
            return ServiceResult<Audition>.Failure("Датата на прослушването трябва да е в бъдещето.");

        var audition = new Audition
        {
            ApplicationId = applicationId,
            ScheduledOn = input.ScheduledOn.ToUniversalTime(),
            Location = input.Location.Trim(),
            Notes = input.Notes?.Trim() ?? string.Empty
        };

        _db.Auditions.Add(audition);
        await _db.SaveChangesAsync();
        return ServiceResult<Audition>.Success(audition);
    }

    public async Task<IReadOnlyList<Audition>> GetForCandidateAsync(string candidateId) =>
        await BaseQuery()
            .Where(a => a.Application!.CandidateId == candidateId)
            .OrderBy(a => a.ScheduledOn)
            .ToListAsync();

    public async Task<IReadOnlyList<Audition>> GetForOrganizerAsync(string organizerId) =>
        await BaseQuery()
            .Where(a => a.Application!.Casting!.OrganizerId == organizerId)
            .OrderBy(a => a.ScheduledOn)
            .ToListAsync();

    public async Task<IReadOnlyList<Audition>> GetAllAsync() =>
        await BaseQuery().OrderBy(a => a.ScheduledOn).ToListAsync();

    public Task<Audition?> GetByIdAsync(int id) =>
        BaseQuery().FirstOrDefaultAsync(a => a.Id == id);

    public async Task<ServiceResult> EvaluateAsync(int auditionId, string userId, bool isAdmin, int score, string feedback)
    {
        if (score < MinScore || score > MaxScore)
            return ServiceResult.Failure($"Оценката трябва да е между {MinScore} и {MaxScore}.");

        var audition = await _db.Auditions
            .Include(a => a.Application)!.ThenInclude(app => app!.Casting)
            .FirstOrDefaultAsync(a => a.Id == auditionId);
        if (audition is null) return ServiceResult.Failure("Прослушването не е намерено.");
        if (!isAdmin && audition.Application!.Casting!.OrganizerId != userId)
            return ServiceResult.Failure("Нямате права да оценявате това прослушване.");

        audition.Score = score;
        audition.Feedback = feedback?.Trim() ?? string.Empty;
        await _db.SaveChangesAsync();

        await _popularity.RecalculateAsync(audition.Application!.CandidateId);
        return ServiceResult.Success();
    }

    private IQueryable<Audition> BaseQuery() =>
        _db.Auditions
            .AsNoTracking()
            .Include(a => a.Application)!.ThenInclude(app => app!.Casting)
            .Include(a => a.Application)!.ThenInclude(app => app!.Candidate);
}
