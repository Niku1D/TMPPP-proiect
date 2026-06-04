using FlowerShop.Models.Entities;
using FlowerShop.Models.ViewModels;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Discounts/{action=Index}/{id?}")]
public class DiscountsController(IDiscountService discounts) : Controller
{
    public async Task<IActionResult> Index() => View(await discounts.GetAllAsync());

    [HttpGet]
    public IActionResult Create() => View(new DiscountFormViewModel { Percentage = 10, IsActive = true });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DiscountFormViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        await discounts.CreateAsync(new DiscountCode
        {
            Code = m.Code.Trim().ToUpper(),
            Percentage = m.Percentage,
            MinOrderTotal = m.MinOrderTotal,
            ExpiresAt = m.ExpiresAt,
            IsActive = m.IsActive,
            MaxUses = m.MaxUses
        });
        TempData["Flash"] = "Discount code created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await discounts.GetByIdAsync(id);
        if (c is null) return NotFound();
        return View(new DiscountFormViewModel
        {
            Id = c.Id, Code = c.Code, Percentage = c.Percentage, MinOrderTotal = c.MinOrderTotal,
            ExpiresAt = c.ExpiresAt, IsActive = c.IsActive, MaxUses = c.MaxUses
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DiscountFormViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var c = await discounts.GetByIdAsync(m.Id);
        if (c is null) return NotFound();
        c.Code = m.Code.Trim().ToUpper();
        c.Percentage = m.Percentage;
        c.MinOrderTotal = m.MinOrderTotal;
        c.ExpiresAt = m.ExpiresAt;
        c.IsActive = m.IsActive;
        c.MaxUses = m.MaxUses;
        await discounts.UpdateAsync(c);
        TempData["Flash"] = "Discount code updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await discounts.DeleteAsync(id);
        TempData["Flash"] = "Discount code removed.";
        return RedirectToAction(nameof(Index));
    }
}
