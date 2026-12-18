using CastingStars.Data.Entities;
using CastingStars.Services.Common;
using CastingStars.Services.Models;

namespace CastingStars.Services.Projects;

public interface IProjectService
{
    Task<IReadOnlyList<Project>> GetLatestAsync(int count = 20);
    Task<IReadOnlyList<Project>> GetByOwnerAsync(string ownerId);
    Task<Project?> GetByIdAsync(int id);
    Task<ServiceResult<Project>> CreateAsync(string ownerId, ProjectInput input);
    Task<ServiceResult> UpdateAsync(int projectId, string userId, bool isAdmin, ProjectInput input);
    Task<ServiceResult> DeleteAsync(int projectId, string userId, bool isAdmin);
}
