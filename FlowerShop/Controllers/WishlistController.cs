using System.Security.Claims;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

[Authorize]
public class WishlistController(IWishlistService wishlist, ICartService cart) : Controller
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        var items = await wishlist.GetAsync(CurrentUserId);
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int productId, string? returnUrl)
    {
        var added = await wishlist.ToggleAsync(CurrentUserId, productId);
        TempData["Flash"] = added ? "Added to wishlist." : "Removed from wishlist.";
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId)
    {
        await wishlist.RemoveAsync(CurrentUserId, productId);
        TempData["Flash"] = "Removed from wishlist.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveToCart(int productId)
    {
        await cart.AddAsync(productId, 1);
        await wishlist.RemoveAsync(CurrentUserId, productId);
        TempData["Flash"] = "Moved to cart.";
        return RedirectToAction(nameof(Index));
    }
}
