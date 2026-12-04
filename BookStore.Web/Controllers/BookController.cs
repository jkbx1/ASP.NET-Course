using System.Text;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using BookStore.Web.Filters;

namespace BookStore.Web.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[ServiceFilter(typeof(SecondTestFilter))]
[MeasureTime]
public class BookController : Controller
{
    // GET /Book/Hello  → zwykły tekst
    public IActionResult Hello() => Content("Witaj w BookStore!", "text/plain; charset=utf-8");

    // GET /Book/Status?code=418 → dowolny kod statusu
    public IActionResult Status(int code = 200) => StatusCode(code);

    [HttpGet("Book/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound();

        return View(book);
    }
    
    // (1) query string:  /Book/Echo?name=Ala&count=3
    public IActionResult Echo([FromQuery] string name = "nieznajomy", [FromQuery] int count = 1) =>
        Content(string.Join("\n", Enumerable.Repeat($"Cześć, {name}!", Math.Clamp(count, 1, 20))));

// (2) zmienna ścieżki:  /Book/Square/7   (segment {id} z domyślnej trasy)
    public IActionResult Square(int id) => Content($"{id}^2 = {id * id}");

// (3) ciało żądania JSON:  POST /Book/Import
    [HttpPost]
    public IActionResult Import([FromBody] BookDto dto) =>
        Json(new { received = dto.Title, dto.Isbn, dto.Price });

// (4) surowy obiekt Request
    public IActionResult Inspect()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Method: {Request.Method}");
        sb.AppendLine($"Path:   {Request.Path}{Request.QueryString}");
        foreach (var h in Request.Headers) sb.AppendLine($"{h.Key}: {h.Value}");
        return Content(sb.ToString(), "text/plain; charset=utf-8");
    }
    
    // zad 1 samodzielne
    public IActionResult Sum(int a, int b) => Content((a+b).ToString());
    
    // zad 2 samodzielne
    public IActionResult UserAgent()
    {
        var ua = Request.Headers.UserAgent.ToString();
        return Content(string.IsNullOrEmpty(ua) ? "Brak nagłówka" : ua, "text/plain; charset=utf-8");
    }
    
    // zad 3 samodzielne
    public IActionResult Health() => Json(new {status = "ok", time=DateTime.Now});
   
    // lab 2 nowe
    public IActionResult Index() => View(BookStoreMemory.Books);
    
    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public IActionResult Create(BookFormViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var newId = BookStoreMemory.Books.Any() ? BookStoreMemory.Books.Max(b => b.Id) + 1 : 1;

        BookStoreMemory.Books.Add(new Book
        {
            Id = newId,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult ByYear(int year)
    {
        var filtered = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();
        return View("Index", filtered);
    }

    public IActionResult ByIsbn(string isbn)
    {
        var cleanInput = Regex.Replace(isbn, @"[-\s]", "");
        var book = BookStoreMemory.Books.FirstOrDefault(b =>
            Regex.Replace(b.Isbn, @"[-\s]", "") == cleanInput);

        if (book == null)
            return NotFound();

        return RedirectToAction(nameof(Details), new { id = book.Id });
    }
    

    // lab 3 samodzielne 1
    public IActionResult Archive(int year, int month)
    {
        var filtered = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();
        return View("Index", filtered);
    }
}