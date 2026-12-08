using CastingStars.Data.Entities;
using CastingStars.Services.Common;
using CastingStars.Services.Models;

namespace CastingStars.Services.Castings;

public interface ICastingService
{
    Task<IReadOnlyList<Casting>> GetAllAsync(string? search = null, bool onlyOpen = false);
    Task<IReadOnlyList<Casting>> GetByOrganizerAsync(int organizerId);
    Task<Casting?> GetByIdAsync(int id);
    Task<ServiceResult<Casting>> CreateAsync(int organizerId, CastingInput input);
    Task<ServiceResult> UpdateAsync(int castingId, int userId, bool isAdmin, CastingInput input);
    Task<ServiceResult> DeleteAsync(int castingId, int userId, bool isAdmin);
}
