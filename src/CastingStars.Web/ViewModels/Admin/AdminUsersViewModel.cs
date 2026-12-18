using CastingStars.Services.Users;

namespace CastingStars.Web.ViewModels.Admin;

public class AdminUsersViewModel
{
    public string? Search { get; set; }
    public IReadOnlyList<UserWithRole> Users { get; set; } = Array.Empty<UserWithRole>();
}
