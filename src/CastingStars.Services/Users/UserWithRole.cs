using CastingStars.Data.Entities;

namespace CastingStars.Services.Users;

/// <summary>A user together with the name of their Identity role.</summary>
public record UserWithRole(ApplicationUser User, string Role);
