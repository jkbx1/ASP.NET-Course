using Microsoft.AspNetCore.Mvc;
using BookStore.Web.Middleware;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index([FromServices] RequestStats stats)
    {
        ViewBag.TotalRequests = stats.Total;
        return View(stats.GetTopPaths(5));
    }
}