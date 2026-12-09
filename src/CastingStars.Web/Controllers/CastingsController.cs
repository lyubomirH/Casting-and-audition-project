using CastingStars.Data.Constants;
using CastingStars.Services.Castings;
using CastingStars.Web.Infrastructure;
using CastingStars.Web.ViewModels.Castings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

public class CastingsController : Controller
{
    private readonly ICastingService _castings;

    public CastingsController(ICastingService castings) => _castings = castings;

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, bool onlyOpen = true)
    {
        var model = new CastingListViewModel
        {
            Search = search,
            OnlyOpen = onlyOpen,
            Castings = await _castings.GetAllAsync(search, onlyOpen)
        };
        return View(model);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var casting = await _castings.GetByIdAsync(id);
        return casting is null ? NotFound() : View(casting);
    }

    [Authorize(Roles = UserRoles.Organizer)]
    public async Task<IActionResult> Mine() =>
        View(await _castings.GetByOrganizerAsync(User.GetUserId()));

    [HttpGet]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public IActionResult Create() => View(new CastingFormViewModel());

    [HttpPost]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Create(CastingFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _castings.CreateAsync(User.GetUserId(), model.ToInput());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Кастингът е публикуван.";
        return RedirectToAction(nameof(Details), new { id = result.Value!.Id });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Edit(int id)
    {
        var casting = await _castings.GetByIdAsync(id);
        if (casting is null) return NotFound();
        if (!User.IsAdmin() && casting.OrganizerId != User.GetUserId()) return Forbid();

        return View(CastingFormViewModel.FromEntity(casting));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Edit(int id, CastingFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var result = await _castings.UpdateAsync(id, User.GetUserId(), User.IsAdmin(), model.ToInput());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Промените са запазени.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Delete(int id)
    {
        var casting = await _castings.GetByIdAsync(id);
        if (casting is null) return NotFound();
        if (!User.IsAdmin() && casting.OrganizerId != User.GetUserId()) return Forbid();

        return View(casting);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _castings.DeleteAsync(id, User.GetUserId(), User.IsAdmin());
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = "Кастингът е изтрит.";
        return User.IsAdmin() ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Mine));
    }
}
