using CastingStars.Services.Accounts;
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
    private readonly IAccountService _accounts;
    private readonly IProjectService _projects;

    public ProfileController(IUserService users, IAccountService accounts, IProjectService projects)
    {
        _users = users;
        _accounts = accounts;
        _projects = projects;
    }

    /// <summary>Профил на потребител. Без id – профилът на текущия потребител.</summary>
    [AllowAnonymous]
    public async Task<IActionResult> Index(int? id)
    {
        if (id is null)
        {
            if (User.Identity?.IsAuthenticated != true) return Challenge();
            id = User.GetUserId();
        }

        var user = await _users.GetProfileAsync(id.Value);
        if (user is null) return NotFound();

        return View(new ProfileViewModel
        {
            User = user,
            IsOwnProfile = user.Id == User.GetUserId(),
            Projects = await _projects.GetByOwnerAsync(user.Id)
        });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit()
    {
        var user = await _accounts.GetByIdAsync(User.GetUserId());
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

        var result = await _accounts.UpdateProfileAsync(User.GetUserId(), model.FullName, model.Bio ?? string.Empty, model.ProfilePictureUrl ?? string.Empty);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Профилът е обновен.";
        return RedirectToAction(nameof(Index));
    }
}
