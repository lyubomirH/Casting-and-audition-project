using CastingStars.Data.Entities;

namespace CastingStars.Web.ViewModels.Admin;

public class AdminUsersViewModel
{
    public string? Search { get; set; }
    public IReadOnlyList<User> Users { get; set; } = Array.Empty<User>();
}
