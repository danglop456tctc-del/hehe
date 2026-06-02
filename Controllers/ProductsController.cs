using Microsoft.AspNetCore.Mvc;
using _2380601787_nhdphuong_Buoi6.Services;

namespace _2380601787_nhdphuong_Buoi6.Controllers;

public sealed class ProductsController(ProductCatalogService productCatalogService) : Controller
{
    public async Task<IActionResult> Index(int? categoryId)
    {
        var viewModel = await productCatalogService.GetProductListAsync(categoryId);
        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await productCatalogService.GetDetailsAsync(id);
        return product is null ? NotFound() : View(product);
    }
}
