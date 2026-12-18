using CastingStars.Data.Entities;
using CastingStars.Services.Common;
using CastingStars.Services.Models;

namespace CastingStars.Services.Auditions;

public interface IAuditionService
{
    Task<ServiceResult<Audition>> ScheduleAsync(int applicationId, string userId, bool isAdmin, AuditionInput input);
    Task<IReadOnlyList<Audition>> GetForCandidateAsync(string candidateId);
    Task<IReadOnlyList<Audition>> GetForOrganizerAsync(string organizerId);
    Task<IReadOnlyList<Audition>> GetAllAsync();
    Task<Audition?> GetByIdAsync(int id);
    Task<ServiceResult> EvaluateAsync(int auditionId, string userId, bool isAdmin, int score, string feedback);
}
