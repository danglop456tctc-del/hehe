using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DemoDatabase.Data;
using DemoDatabase.Models;

namespace DemoDatabase.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string category)
    {
        var booksQuery = _context.Books.Include(b => b.Category).AsQueryable();
        var selected = string.IsNullOrEmpty(category) ? "Tất cả" : category;

        var filteredBooks = selected == "Tất cả"
            ? booksQuery.ToList()
            : booksQuery.Where(b => b.Category.CategoryName == selected).ToList();

        var categories = booksQuery
            .GroupBy(b => b.Category.CategoryName)
            .Select(g => new CategorySummary { Category = g.Key, Count = g.Count() })
            .OrderBy(c => c.Category)
            .ToList();

        categories.Insert(0, new CategorySummary { Category = "Tất cả", Count = booksQuery.Count() });

        var model = new HomeIndexViewModel
        {
            Categories = categories,
            Books = filteredBooks,
            SelectedCategory = selected
        };

        return View(model);
    }

    public IActionResult Details(int id)
    {
        var book = _context.Books.Include(b => b.Category).FirstOrDefault(b => b.BookId == id);
        if (book == null) return NotFound();
        return View(book);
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
}
