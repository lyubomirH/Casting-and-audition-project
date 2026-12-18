using CastingStars.Data.Constants;
using CastingStars.Services.Admin;
using CastingStars.Services.Castings;
using CastingStars.Services.Projects;
using CastingStars.Services.Users;
using CastingStars.Web.Infrastructure;
using CastingStars.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

/// <summary>Администраторски панел: статистика, потребители и модерация.</summary>
[Authorize(Roles = UserRoles.Admin)]
public class AdminController : Controller
{
    private readonly IAdminService _admin;
    private readonly IUserService _users;
    private readonly ICastingService _castings;
    private readonly IProjectService _projects;

    public AdminController(IAdminService admin, IUserService users, ICastingService castings, IProjectService projects)
    {
        _admin = admin;
        _users = users;
        _castings = castings;
        _projects = projects;
    }

    public async Task<IActionResult> Index()
    {
        var castings = await _castings.GetAllAsync();
        return View(new AdminDashboardViewModel
        {
            Statistics = await _admin.GetStatisticsAsync(),
            LatestCastings = castings.OrderByDescending(c => c.CreatedOn).Take(10).ToList(),
            LatestProjects = await _projects.GetLatestAsync(10)
        });
    }

    public async Task<IActionResult> Users(string? search) =>
        View(new AdminUsersViewModel { Search = search, Users = await _users.GetAllAsync(search) });

    [HttpPost]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        var result = await _users.ChangeRoleAsync(id, role, User.GetUserId());
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Ролята е променена." : result.Error;
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var result = await _users.DeleteAsync(id, User.GetUserId());
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Потребителят е изтрит." : result.Error;
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> RecalculatePopularity()
    {
        var count = await _admin.RecalculateAllPopularityAsync();
        TempData["Success"] = $"Popularity е преизчислена за {count} потребители.";
        return RedirectToAction(nameof(Index));
    }
}
