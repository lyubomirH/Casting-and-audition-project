using CastingStars.Data.Entities;
using CastingStars.Data;
using CastingStars.Services.Common;
using CastingStars.Services.Models;
using CastingStars.Services.Popularity;
using Microsoft.EntityFrameworkCore;

namespace CastingStars.Services.Projects;

public class ProjectService : IProjectService
{
    private readonly CastingStarsDbContext _db;
    private readonly IPopularityService _popularity;
    private readonly TimeProvider _time;

    public ProjectService(CastingStarsDbContext db, IPopularityService popularity, TimeProvider time)
    {
        _db = db;
        _popularity = popularity;
        _time = time;
    }

    public async Task<IReadOnlyList<Project>> GetLatestAsync(int count = 20) =>
        await _db.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedOn)
            .Take(count)
            .ToListAsync();

    public async Task<IReadOnlyList<Project>> GetByOwnerAsync(string ownerId) =>
        await _db.Projects
            .AsNoTracking()
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.CreatedOn)
            .ToListAsync();

    public Task<Project?> GetByIdAsync(int id) =>
        _db.Projects.AsNoTracking().Include(p => p.Owner).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<ServiceResult<Project>> CreateAsync(string ownerId, ProjectInput input)
    {
        var error = Validate(input);
        if (error is not null) return ServiceResult<Project>.Failure(error);

        var project = new Project { OwnerId = ownerId, CreatedOn = _time.GetUtcNow().UtcDateTime };
        Apply(project, input);

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
        await _popularity.RecalculateAsync(ownerId);
        return ServiceResult<Project>.Success(project);
    }

    public async Task<ServiceResult> UpdateAsync(int projectId, string userId, bool isAdmin, ProjectInput input)
    {
        var project = await _db.Projects.FindAsync(projectId);
        if (project is null) return ServiceResult.Failure("Проектът не е намерен.");
        if (!isAdmin && project.OwnerId != userId) return ServiceResult.Failure("Нямате права да редактирате този проект.");

        var error = Validate(input);
        if (error is not null) return ServiceResult.Failure(error);

        Apply(project, input);
        await _db.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int projectId, string userId, bool isAdmin)
    {
        var project = await _db.Projects.FindAsync(projectId);
        if (project is null) return ServiceResult.Failure("Проектът не е намерен.");
        if (!isAdmin && project.OwnerId != userId) return ServiceResult.Failure("Нямате права да изтриете този проект.");

        var ownerId = project.OwnerId;
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
        await _popularity.RecalculateAsync(ownerId);
        return ServiceResult.Success();
    }

    private static string? Validate(ProjectInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Title)) return "Заглавието е задължително.";
        if (string.IsNullOrWhiteSpace(input.Description)) return "Описанието е задължително.";
        if (!UrlValidator.IsSafeOrEmpty(input.MediaUrl)) return "Линкът към медия трябва да е валиден http/https адрес.";
        return null;
    }

    private static void Apply(Project project, ProjectInput input)
    {
        project.Title = input.Title.Trim();
        project.Description = input.Description.Trim();
        project.MediaUrl = input.MediaUrl?.Trim() ?? string.Empty;
    }
}
