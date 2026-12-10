using CastingStars.Services.Projects;
using CastingStars.Web.Infrastructure;
using CastingStars.Web.ViewModels.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

/// <summary>Творчески проекти (дигитално портфолио).</summary>
public class ProjectsController : Controller
{
    private readonly IProjectService _projects;

    public ProjectsController(IProjectService projects) => _projects = projects;

    [AllowAnonymous]
    public async Task<IActionResult> Index() => View(await _projects.GetLatestAsync(30));

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        return project is null ? NotFound() : View(project);
    }

    [HttpGet]
    [Authorize]
    public IActionResult Create() => View(new ProjectFormViewModel());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(ProjectFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _projects.CreateAsync(User.GetUserId(), model.ToInput());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Проектът е добавен в портфолиото ви.";
        return RedirectToAction(nameof(Details), new { id = result.Value!.Id });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project is null) return NotFound();
        if (!User.IsAdmin() && project.OwnerId != User.GetUserId()) return Forbid();

        return View(ProjectFormViewModel.FromEntity(project));
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var result = await _projects.UpdateAsync(id, User.GetUserId(), User.IsAdmin(), model.ToInput());
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Промените са запазени.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _projects.DeleteAsync(id, User.GetUserId(), User.IsAdmin());
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Проектът е изтрит." : result.Error;
        return result.Succeeded
            ? RedirectToAction("Index", "Profile")
            : RedirectToAction(nameof(Details), new { id });
    }
}
