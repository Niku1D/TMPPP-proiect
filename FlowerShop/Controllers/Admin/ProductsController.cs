using FlowerShop.Models.Entities;
using FlowerShop.Models.ViewModels;
using FlowerShop.Patterns.Creational;
using FlowerShop.Patterns.Structural;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Products/{action=Index}/{id?}")]
public class ProductsController(IProductService products) : Controller
{
    public async Task<IActionResult> Index()
    {
        var items = await products.SearchAsync(new ProductFilter());
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel { Categories = await products.CategoriesAsync() };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await products.CategoriesAsync();
            return View(model);
        }
        await products.CreateAsync(ToEntity(model));
        TempData["Flash"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await products.GetAsync(id);
        if (p is null) return NotFound();
        return View(new ProductFormViewModel
        {
            Id = p.Id, Name = p.Name, Description = p.Description, Price = p.Price, Stock = p.Stock,
            Color = p.Color, ImageUrl = p.ImageUrl, CategoryId = p.CategoryId, Sku = p.Sku, IsFeatured = p.IsFeatured,
            Categories = await products.CategoriesAsync()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await products.CategoriesAsync();
            return View(model);
        }
        var p = await products.GetAsync(model.Id);
        if (p is null) return NotFound();
        p.Name = model.Name;
        p.Description = model.Description;
        p.Price = model.Price;
        p.Stock = model.Stock;
        p.Color = model.Color;
        p.ImageUrl = model.ImageUrl;
        p.CategoryId = model.CategoryId;
        p.Sku = model.Sku;
        p.IsFeatured = model.IsFeatured;
        await products.UpdateAsync(p);
        TempData["Flash"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await products.DeleteAsync(id);
        TempData["Flash"] = "Product removed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Duplicate(int id)
    {
        var source = await products.GetAsync(id);
        if (source is null) return NotFound();

        var template = new ProductTemplate(source);
        var clone = template.Clone();
        await products.CreateAsync(clone);
        TempData["Flash"] = $"Duplicated '{source.Name}'.";
        return RedirectToAction(nameof(Edit), new { id = clone.Id });
    }

    private static Product ToEntity(ProductFormViewModel m) => new()
    {
        Name = m.Name,
        Description = m.Description,
        Price = m.Price,
        Stock = m.Stock,
        Color = m.Color,
        ImageUrl = m.ImageUrl,
        CategoryId = m.CategoryId,
        Sku = m.Sku,
        IsFeatured = m.IsFeatured,
        IsActive = true,
        CreatedAt = DateTime.UtcNow
    };
}
