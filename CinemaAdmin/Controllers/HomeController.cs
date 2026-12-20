using CinemaAdmin.Services;
using Microsoft.AspNetCore.Mvc;

namespace CinemaAdmin.Controllers;

public sealed class HomeController(IDashboardService dashboard) : Controller
{
    public async Task<IActionResult> Index() => View(await dashboard.GetAsync());
    public IActionResult Error() => View("Error");
}
