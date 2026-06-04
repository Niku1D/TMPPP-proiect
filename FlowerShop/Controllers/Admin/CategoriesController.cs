using FlowerShop.Models.Entities;
using FlowerShop.Models.ViewModels;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Categories/{action=Index}/{id?}")]
public class CategoriesController(ICategoryService categories) : Controller
{
    public async Task<IActionResult> Index() => View(await categories.GetAllAsync());

    [HttpGet]
    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        await categories.CreateAsync(new Category { Name = m.Name, Description = m.Description, Icon = m.Icon });
        TempData["Flash"] = "Category created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await categories.GetAsync(id);
        if (c is null) return NotFound();
        return View(new CategoryFormViewModel { Id = c.Id, Name = c.Name, Description = c.Description, Icon = c.Icon });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var c = await categories.GetAsync(m.Id);
        if (c is null) return NotFound();
        c.Name = m.Name;
        c.Description = m.Description;
        c.Icon = m.Icon;
        await categories.UpdateAsync(c);
        TempData["Flash"] = "Category updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, error) = await categories.DeleteAsync(id);
        if (!ok) TempData["FlashError"] = error;
        else TempData["Flash"] = "Category removed.";
        return RedirectToAction(nameof(Index));
    }
}
