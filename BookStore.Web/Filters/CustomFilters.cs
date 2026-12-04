using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using BookStore.Web.Models;

namespace BookStore.Web.Filters;

public class LogActionFilter : IActionFilter
{
    private readonly ILogger<LogActionFilter> _log;
    public LogActionFilter(ILogger<LogActionFilter> log) => _log = log;

    public void OnActionExecuting(ActionExecutingContext c) =>
        _log.LogInformation("START {Action}({Args})", c.ActionDescriptor.DisplayName,
            string.Join(", ", c.ActionArguments.Select(a => $"{a.Key}={a.Value}")));

    public void OnActionExecuted(ActionExecutedContext c) =>
        _log.LogInformation("KONIEC {Action}", c.ActionDescriptor.DisplayName);
}

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _log;
    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> log) => _log = log;

    public void OnException(ExceptionContext context)
    {
        _log.LogError(context.Exception, "Nieobsłużony wyjątek w {Path}", context.HttpContext.Request.Path);

        if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = 500,
                Title = "Wewnętrzny błąd serwera",
                Detail = context.Exception.Message
            })
            {
                StatusCode = 500
            };
        }
        else
        {
            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
            {
                Model = new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier
                }
            };

            var result = new ViewResult
            {
                ViewName = "~/Views/Shared/Error.cshtml",
                ViewData = viewData,
                StatusCode = 500
            };
            context.Result = result;
        }

        context.ExceptionHandled = true;
    }
}

// lab 3 zad sam 3 
public class MeasureTimeAttribute : ActionFilterAttribute
{
    private Stopwatch? _sw;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        _sw = Stopwatch.StartNew();
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (_sw != null)
        {
            _sw.Stop();
            context.HttpContext.Response.Headers["X-Action-Ms"] = _sw.ElapsedMilliseconds.ToString();
        }
    }
}

//lab 3 zad sam 4
public class SecondTestFilter : IActionFilter, IOrderedFilter
{
    private readonly ILogger<SecondTestFilter> _log;
    public int Order { get; set; }

    public SecondTestFilter(ILogger<SecondTestFilter> log) => _log = log;

    public void OnActionExecuting(ActionExecutingContext context) =>
        _log.LogInformation(">>> [Filtr 2] OnActionExecuting (Order={Order})", Order);

    public void OnActionExecuted(ActionExecutedContext context) =>
        _log.LogInformation("<<< [Filtr 2] OnActionExecuted (Order={Order})", Order);
}