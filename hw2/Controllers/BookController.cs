using hw2.Models;
using hw2.Services;
using Microsoft.AspNetCore.Mvc;

namespace hw2.Controllers;

public class BookController(IBookService bookService) : Controller
{
    [HttpGet]
    [Route("/book")]
    public IActionResult Index() => View(bookService.GetAll());
    [HttpGet]
    [Route("/book/{id}")]
    public IActionResult Details(int id)
    {
        var book = bookService.GetById(id);
        if (book == null) return NotFound();
        return View(book);
    }
    [Route("/book/create")]
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Book book)
    {
        bookService.Add(book);
        return RedirectToAction("Index");
    }
}