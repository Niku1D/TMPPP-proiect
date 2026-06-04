using FlowerShop.Models.ViewModels;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

[Authorize]
public class CartController(ICartService cart, IDiscountService discounts) : Controller
{
    public async Task<IActionResult> Index(string? code)
    {
        var lines = await cart.GetLinesAsync();
        var subtotal = lines.Sum(l => l.Subtotal);

        var vm = new CartPageViewModel
        {
            Lines = lines,
            Subtotal = subtotal,
            DiscountCode = code
        };

        if (!string.IsNullOrWhiteSpace(code))
        {
            var (discount, error) = await discounts.ValidateAsync(code, subtotal);
            if (discount is not null)
                vm.DiscountAmount = Math.Round(subtotal * discount.Percentage / 100m, 2);
            else if (!string.IsNullOrEmpty(error))
                vm.DiscountError = error;
        }

        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        await cart.AddAsync(productId, quantity);
        TempData["Flash"] = "Added to cart.";
        return RedirectToAction("Details", "Catalog", new { id = productId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Update(int productId, int quantity)
    {
        cart.UpdateQuantity(productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        cart.Remove(productId);
        TempData["Flash"] = "Item removed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ApplyCode(string code) =>
        RedirectToAction(nameof(Index), new { code });
}
