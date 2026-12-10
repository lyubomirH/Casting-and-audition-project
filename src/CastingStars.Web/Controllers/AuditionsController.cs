using CastingStars.Data.Constants;
using CastingStars.Services.Applications;
using CastingStars.Services.Auditions;
using CastingStars.Web.Infrastructure;
using CastingStars.Web.ViewModels.Auditions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

[Authorize]
public class AuditionsController : Controller
{
    private readonly IAuditionService _auditions;
    private readonly IApplicationService _applications;

    public AuditionsController(IAuditionService auditions, IApplicationService applications)
    {
        _auditions = auditions;
        _applications = applications;
    }

    /// <summary>Прослушванията на текущия потребител според ролята му.</summary>
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var list = User.IsAdmin() ? await _auditions.GetAllAsync()
            : User.IsOrganizer() ? await _auditions.GetForOrganizerAsync(userId)
            : await _auditions.GetForCandidateAsync(userId);

        return View(list);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Schedule(int applicationId)
    {
        var application = await _applications.GetByIdAsync(applicationId);
        if (application is null) return NotFound();
        if (!User.IsAdmin() && application.Casting!.OrganizerId != User.GetUserId()) return Forbid();

        if (application.Status != ApplicationStatuses.Approved || application.Audition is not null)
        {
            TempData["Error"] = "Прослушване може да се насрочи само веднъж и само за одобрена кандидатура.";
            return RedirectToAction("ForCasting", "Applications", new { castingId = application.CastingId });
        }

        return View(new ScheduleAuditionViewModel
        {
            ApplicationId = application.Id,
            CastingId = application.CastingId,
            CandidateName = application.Candidate?.FullName ?? string.Empty,
            CastingTitle = application.Casting?.Title ?? string.Empty,
            Location = application.Casting?.Location ?? string.Empty
        });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Schedule(ScheduleAuditionViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _auditions.ScheduleAsync(model.ApplicationId, User.GetUserId(), User.IsAdmin(), model.ToInput());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Прослушването е насрочено.";
        return RedirectToAction("ForCasting", "Applications", new { castingId = model.CastingId });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Evaluate(int id)
    {
        var audition = await _auditions.GetByIdAsync(id);
        if (audition is null) return NotFound();
        if (!User.IsAdmin() && audition.Application!.Casting!.OrganizerId != User.GetUserId()) return Forbid();

        return View(new EvaluateAuditionViewModel
        {
            Id = audition.Id,
            CandidateName = audition.Application!.Candidate?.FullName ?? string.Empty,
            CastingTitle = audition.Application.Casting?.Title ?? string.Empty,
            ScheduledOn = audition.ScheduledOn,
            Score = audition.Score,
            Feedback = audition.Feedback
        });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.OrganizerOrAdmin)]
    public async Task<IActionResult> Evaluate(EvaluateAuditionViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _auditions.EvaluateAsync(model.Id, User.GetUserId(), User.IsAdmin(), model.Score!.Value, model.Feedback ?? string.Empty);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Оценката е записана.";
        return RedirectToAction(nameof(Index));
    }
}
