using CastingStars.Data.Entities;
using CastingStars.Services.Common;

namespace CastingStars.Services.Applications;

public interface IApplicationService
{
    Task<ServiceResult<Application>> ApplyAsync(int castingId, int candidateId, string coverLetter);
    Task<IReadOnlyList<Application>> GetByCandidateAsync(int candidateId);
    Task<ServiceResult<IReadOnlyList<Application>>> GetByCastingAsync(int castingId, int userId, bool isAdmin);
    Task<Application?> GetByIdAsync(int id);
    Task<ServiceResult> ChangeStatusAsync(int applicationId, int userId, bool isAdmin, string status);
    Task<ServiceResult> WithdrawAsync(int applicationId, int candidateId);
}
