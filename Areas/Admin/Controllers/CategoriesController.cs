using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _2380601787_nhdphuong_Buoi6.Models;
using _2380601787_nhdphuong_Buoi6.Models.ViewModels;
using _2380601787_nhdphuong_Buoi6.Services;

namespace _2380601787_nhdphuong_Buoi6.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class CategoriesController(CategoryAdminService categoryAdminService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await categoryAdminService.GetAllAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Category());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await categoryAdminService.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await categoryAdminService.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await categoryAdminService.UpdateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await categoryAdminService.GetByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var viewModel = new AdminCategoryDeleteViewModel
        {
            Id = category.Id,
            Name = category.Name,
            ProductCount = await categoryAdminService.GetProductCountAsync(category.Id)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await categoryAdminService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
