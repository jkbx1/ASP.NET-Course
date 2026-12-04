using System.Text;
using BookStore.Web.Filters;
using BookStore.Web.Models;
using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[ServiceFilter(typeof(SecondTestFilter))]
[MeasureTime]
public class BookController : Controller
{
    private readonly IBookService _books;

    public BookController(IBookService books) => _books = books;

    //lab 1 
    public IActionResult Hello() => Content("Witaj w BookStore!", "text/plain; charset=utf-8");

    public IActionResult Status(int code = 200) => StatusCode(code);

    public IActionResult Echo([FromQuery] string name = "nieznajomy", [FromQuery] int count = 1) =>
        Content(string.Join("\n", Enumerable.Repeat($"Cześć, {name}!", Math.Clamp(count, 1, 20))));

    public IActionResult Square(int id) => Content($"{id}^2 = {id * id}");

    [HttpPost]
    public IActionResult Import([FromBody] BookDto dto) =>
        Json(new { received = dto.Title, dto.Isbn, dto.Price });

    public IActionResult Inspect()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Method: {Request.Method}");
        sb.AppendLine($"Path:   {Request.Path}{Request.QueryString}");
        foreach (var h in Request.Headers) sb.AppendLine($"{h.Key}: {h.Value}");
        return Content(sb.ToString(), "text/plain; charset=utf-8");
    }

    public IActionResult Sum(int a, int b) => Content((a + b).ToString());

    public IActionResult UserAgent()
    {
        var ua = Request.Headers.UserAgent.ToString();
        return Content(string.IsNullOrEmpty(ua) ? "Brak nagłówka" : ua, "text/plain; charset=utf-8");
    }

    public IActionResult Health() => Json(new { status = "ok", time = DateTime.Now });

    // lab 3 i 4
    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            return NotFound();

        return View(book);
    }

    public async Task<IActionResult> ByYear(int year)
    {
        var all = await _books.GetPageAsync(1, 100);
        var filtered = all.Items.Where(b => b.PublicationDate?.Year == year).ToList();
        return View("Index", new PagedResult<Book>(filtered, 1, 100, filtered.Count));
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = await _books.GetByIsbnAsync(isbn);
        if (book == null)
            return NotFound();

        return RedirectToAction(nameof(Details), new { id = book.Id });
    }

    public async Task<IActionResult> Archive(int year, int month) => await ByYear(year);

    //lab 4
    public async Task<IActionResult> Index(int page = 1, int pageSize = 5, string? search = null, string? sort = "title", string? dir = "asc")
    {
        ViewBag.Search = search;
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;
        var result = await _books.GetPageAsync(page, pageSize, search, sort, dir);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (await _books.IsbnExistsAsync(vm.Isbn))
            ModelState.AddModelError(nameof(vm.Isbn), "Książka o podanym numerze ISBN już istnieje.");

        if (!ModelState.IsValid)
            return View(vm);

        await _books.AddAsync(new Book
        {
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

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            return NotFound();

        return View(new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate,
            NumPages = book.NumPages,
            Price = book.Price,
            Author = book.Author
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
    {
        if (id != vm.Id)
            return BadRequest();

        if (await _books.IsbnExistsAsync(vm.Isbn, excludeId: id))
            ModelState.AddModelError(nameof(vm.Isbn), "Inna książka posiada już ten numer ISBN.");

        if (!ModelState.IsValid)
            return View(vm);

        var updated = await _books.UpdateAsync(new Book
        {
            Id = vm.Id,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        if (!updated)
            return NotFound();

        TempData["Success"] = $"Zaktualizowano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _books.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        TempData["Success"] = "Usunięto książkę.";
        return RedirectToAction(nameof(Index));
    }
}