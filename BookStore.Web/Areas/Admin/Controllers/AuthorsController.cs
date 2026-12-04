using Microsoft.AspNetCore.Mvc;
using BookStore.Web.Models;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AuthorsController : Controller
{
    public IActionResult Index() => View(AuthorStoreMemory.Authors);

    [HttpGet]
    public IActionResult Create() => View(new Author());

    [HttpPost]
    public IActionResult Create(Author author)
    {
        if (string.IsNullOrWhiteSpace(author.Name))
        {
            ModelState.AddModelError(nameof(author.Name), "Nazwa autora jest wymagana");
            return View(author);
        }

        author.Id = AuthorStoreMemory.Authors.Any() ? AuthorStoreMemory.Authors.Max(a => a.Id) + 1 : 1;
        AuthorStoreMemory.Authors.Add(author);

        return RedirectToAction(nameof(Index));
    }
}