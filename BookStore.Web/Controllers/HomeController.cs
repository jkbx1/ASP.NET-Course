using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using BookStore.Web.Models;

namespace BookStore.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    public IActionResult Docs(string? path)
    {
        return Content($"Przechwycona ścieżka: {path ?? "(brak)"}", "text/plain; charset=utf-8");
    }
    
    public IActionResult Routes([FromServices] IActionDescriptorCollectionProvider provider)
    {
        var routes = provider.ActionDescriptors.Items
            .OfType<ControllerActionDescriptor>()
            .Select(d =>
            {
                var template = d.AttributeRouteInfo?.Template
                               ?? $"{(d.RouteValues.ContainsKey("area") && d.RouteValues["area"] != null ? d.RouteValues["area"] + "/" : "")}{d.ControllerName}/{d.ActionName}";
                var methods = d.ActionConstraints?.OfType<HttpMethodActionConstraint>()
                    .SelectMany(c => c.HttpMethods).Distinct() ?? new[] { "ANY" };
                return new
                {
                    Url = "/" + template.TrimStart('/'),
                    Target = $"{d.ControllerName}.{d.ActionName}",
                    Methods = string.Join(", ", methods)
                };
            })
            .OrderBy(r => r.Url)
            .ToList();

        return View(routes);
    }
    public IActionResult Boom() => throw new InvalidOperationException("Celowy wyjątek");

    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        ViewBag.Code = code;
        ViewBag.Description = code switch
        {
            404 => "Nie znaleziono żądanej strony lub zasobu.",
            403 => "Brak dostępu do tego zasobu.",
            418 => "Jestem czajniczkiem (I'm a teapot).",
            500 => "Wystąpił wewnętrzny błąd serwera.",
            _ => "Wystąpił błąd HTTP."
        };
        return View();
    }
}
