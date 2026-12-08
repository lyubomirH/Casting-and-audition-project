using CastingStars.Data.Entities;
using CastingStars.Services.Common;
using CastingStars.Services.Models;

namespace CastingStars.Services.Projects;

public interface IProjectService
{
    Task<IReadOnlyList<Project>> GetLatestAsync(int count = 20);
    Task<IReadOnlyList<Project>> GetByOwnerAsync(int ownerId);
    Task<Project?> GetByIdAsync(int id);
    Task<ServiceResult<Project>> CreateAsync(int ownerId, ProjectInput input);
    Task<ServiceResult> UpdateAsync(int projectId, int userId, bool isAdmin, ProjectInput input);
    Task<ServiceResult> DeleteAsync(int projectId, int userId, bool isAdmin);
}
