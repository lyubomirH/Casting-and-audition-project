using System.Diagnostics;
using CastingStars.Services.Castings;
using CastingStars.Services.Projects;
using CastingStars.Services.Users;
using CastingStars.Web.Models;
using CastingStars.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

namespace CastingStars.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICastingService _castings;
    private readonly IUserService _users;
    private readonly IProjectService _projects;

    public HomeController(ICastingService castings, IUserService users, IProjectService projects)
    {
        _castings = castings;
        _users = users;
        _projects = projects;
    }

    public async Task<IActionResult> Index()
    {
        var open = await _castings.GetAllAsync(onlyOpen: true);
        return View(new HomeViewModel
        {
            OpenCastings = open.Take(6).ToList(),
            TopTalents = await _users.GetTopTalentsAsync(5),
            LatestProjects = await _projects.GetLatestAsync(3)
        });
    }

    public IActionResult Privacy() => View();

    /// <summary>Персонализирани страници за HTTP грешки (404, 403 и др.).</summary>
    [Route("Home/StatusCode/{code:int}")]
    public IActionResult StatusCodePage(int code)
    {
        Response.StatusCode = code;
        return code == StatusCodes.Status404NotFound ? View("NotFound") : View("StatusCode", code);
    }

    /// <summary>Страница при необработено изключение (500).</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
