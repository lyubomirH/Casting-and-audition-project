using CastingStars.Data.Entities;
using CastingStars.Services.Common;

namespace CastingStars.Services.Applications;

public interface IApplicationService
{
    Task<ServiceResult<Application>> ApplyAsync(int castingId, string candidateId, string coverLetter);
    Task<IReadOnlyList<Application>> GetByCandidateAsync(string candidateId);
    Task<ServiceResult<IReadOnlyList<Application>>> GetByCastingAsync(int castingId, string userId, bool isAdmin);
    Task<Application?> GetByIdAsync(int id);
    Task<ServiceResult> ChangeStatusAsync(int applicationId, string userId, bool isAdmin, string status);
    Task<ServiceResult> WithdrawAsync(int applicationId, string candidateId);
}
