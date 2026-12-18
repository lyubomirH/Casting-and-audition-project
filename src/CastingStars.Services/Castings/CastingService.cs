using CastingStars.Data.Entities;
using CastingStars.Data;
using CastingStars.Services.Common;
using CastingStars.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Castings;

public class CastingService : ICastingService
{
    private readonly CastingStarsDbContext _db;
    private readonly TimeProvider _time;

    public CastingService(CastingStarsDbContext db, TimeProvider time)
    {
        _db = db;
        _time = time;
    }

    private DateTime UtcNow => _time.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<Casting>> GetAllAsync(string? search = null, bool onlyOpen = false)
    {
        var query = _db.Castings
            .AsNoTracking()
            .Include(c => c.Organizer)
            .Include(c => c.Applications)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            // LINQ се превежда до параметризирана SQL заявка – защита от SQL Injection.
            query = query.Where(c =>
                c.Title.Contains(term) ||
                c.Description.Contains(term) ||
                c.Requirements.Contains(term) ||
                c.Location.Contains(term));
        }

        if (onlyOpen)
        {
            var now = UtcNow;
            query = query.Where(c => c.Deadline >= now);
        }

        return await query.OrderBy(c => c.Deadline).ToListAsync();
    }

    public async Task<IReadOnlyList<Casting>> GetByOrganizerAsync(string organizerId) =>
        await _db.Castings
            .AsNoTracking()
            .Include(c => c.Applications)
            .Where(c => c.OrganizerId == organizerId)
            .OrderByDescending(c => c.CreatedOn)
            .ToListAsync();

    public Task<Casting?> GetByIdAsync(int id) =>
        _db.Castings
            .AsNoTracking()
            .Include(c => c.Organizer)
            .Include(c => c.Applications)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<ServiceResult<Casting>> CreateAsync(string organizerId, CastingInput input)
    {
        var error = Validate(input);
        if (error is not null) return ServiceResult<Casting>.Failure(error);

        var casting = new Casting
        {
            OrganizerId = organizerId,
            CreatedOn = UtcNow
        };
        Apply(casting, input);

        _db.Castings.Add(casting);
        await _db.SaveChangesAsync();
        return ServiceResult<Casting>.Success(casting);
    }

    public async Task<ServiceResult> UpdateAsync(int castingId, string userId, bool isAdmin, CastingInput input)
    {
        var casting = await _db.Castings.FindAsync(castingId);
        if (casting is null) return ServiceResult.Failure("Кастингът не е намерен.");
        if (!isAdmin && casting.OrganizerId != userId)
            return ServiceResult.Failure("Нямате права да редактирате този кастинг.");

        var error = Validate(input);
        if (error is not null) return ServiceResult.Failure(error);

        Apply(casting, input);
        await _db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int castingId, string userId, bool isAdmin)
    {
        var casting = await _db.Castings.FindAsync(castingId);
        if (casting is null) return ServiceResult.Failure("Кастингът не е намерен.");
        if (!isAdmin && casting.OrganizerId != userId)
            return ServiceResult.Failure("Нямате права да изтриете този кастинг.");

        _db.Castings.Remove(casting);
        await _db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    private string? Validate(CastingInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Title)) return "Заглавието е задължително.";
        if (string.IsNullOrWhiteSpace(input.Description)) return "Описанието е задължително.";
        if (input.Deadline.ToUniversalTime() <= UtcNow) return "Крайният срок трябва да е в бъдещето.";
        return null;
    }

    private static void Apply(Casting casting, CastingInput input)
    {
        casting.Title = input.Title.Trim();
        casting.Description = input.Description.Trim();
        casting.Requirements = input.Requirements?.Trim() ?? string.Empty;
        casting.Location = input.Location?.Trim() ?? string.Empty;
        casting.Deadline = input.Deadline.ToUniversalTime();
    }
}
