using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _2380601787_nhdphuong_Buoi6.Models;
using _2380601787_nhdphuong_Buoi6.Services;

namespace _2380601787_nhdphuong_Buoi6.Controllers;

public class HomeController(ProductCatalogService productCatalogService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await productCatalogService.GetHomeDataAsync());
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
