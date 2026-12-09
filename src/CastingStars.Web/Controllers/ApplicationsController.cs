using CastingStars.Data.Constants;
using CastingStars.Services.Applications;
using CastingStars.Services.Castings;
using CastingStars.Web.Infrastructure;
using CastingStars.Web.ViewModels.Applications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

[Authorize]
public class ApplicationsController : Controller
{
    private readonly IApplicationService _applications;
    private readonly ICastingService _castings;

    public ApplicationsController(IApplicationService applications, ICastingService castings)
    {
        _applications = applications;
        _castings = castings;
    }

    [HttpGet]
    [Authorize(Roles = UserRoles.Candidate)]
    public async Task<IActionResult> Create(int castingId)
    {
        var casting = await _castings.GetByIdAsync(castingId);
        if (casting is null) return NotFound();
        if (!casting.IsOpen(DateTime.UtcNow))
        {
            TempData["Error"] = "Крайният срок за кандидатстване е изтекъл.";
            return RedirectToAction("Details", "Castings", new { id = castingId });
        }

        return View(new ApplyViewModel { CastingId = casting.Id, CastingTitle = casting.Title });
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Candidate)]
    public async Task<IActionResult> Create(ApplyViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _applications.ApplyAsync(model.CastingId, User.GetUserId(), model.CoverLetter);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Кандидатурата е изпратена успешно.";
        return RedirectToAction(nameof(Mine));
    }

    [Authorize(Roles = UserRoles.Candidate)]
    public async Task<IActionResult> Mine() =>
        View(await _applications.GetByCandidateAsync(User.GetUserId()));

    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> ForCasting(int castingId)
    {
        var casting = await _castings.GetByIdAsync(castingId);
        if (casting is null) return NotFound();

        var result = await _applications.GetByCastingAsync(castingId, User.GetUserId(), User.IsAdmin());
        if (!result.Succeeded) return Forbid();

        return View(new CastingApplicationsViewModel { Casting = casting, Applications = result.Value! });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> ChangeStatus(int id, string status, int castingId)
    {
        var result = await _applications.ChangeStatusAsync(id, User.GetUserId(), User.IsAdmin(), status);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Статусът е променен." : result.Error;
        return RedirectToAction(nameof(ForCasting), new { castingId });
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Candidate)]
    public async Task<IActionResult> Withdraw(int id)
    {
        var result = await _applications.WithdrawAsync(id, User.GetUserId());
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Кандидатурата е оттеглена." : result.Error;
        return RedirectToAction(nameof(Mine));
    }
}
