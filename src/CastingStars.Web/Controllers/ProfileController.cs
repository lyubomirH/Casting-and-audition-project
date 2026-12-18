using CastingStars.Services.Projects;
using CastingStars.Services.Users;
using CastingStars.Web.Infrastructure;
using CastingStars.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

public class ProfileController : Controller
{
    private readonly IUserService _users;
    private readonly IProjectService _projects;

    public ProfileController(IUserService users, IProjectService projects)
    {
        _users = users;
        _projects = projects;
    }

    /// <summary>Профил на потребител. Без id – профилът на текущия потребител.</summary>
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            if (User.Identity?.IsAuthenticated != true) return Challenge();
            id = User.GetUserId();
        }

        var profile = await _users.GetProfileAsync(id);
        if (profile is null) return NotFound();

        return View(new ProfileViewModel
        {
            User = profile.User,
            Role = profile.Role,
            IsOwnProfile = profile.User.Id == User.GetUserId(),
            Projects = await _projects.GetByOwnerAsync(profile.User.Id)
        });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit()
    {
        var user = await _users.GetByIdAsync(User.GetUserId());
        if (user is null) return NotFound();

        return View(new EditProfileViewModel
        {
            FullName = user.FullName,
            Bio = user.Bio,
            ProfilePictureUrl = user.ProfilePictureUrl
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _users.UpdateProfileAsync(User.GetUserId(), model.FullName, model.Bio ?? string.Empty, model.ProfilePictureUrl ?? string.Empty);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Профилът е обновен.";
        return RedirectToAction(nameof(Index));
    }
}
