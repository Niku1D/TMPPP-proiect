using System.Security.Claims;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

[Authorize]
public class OrderController(IOrderService orders) : Controller
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Place(string? discountCode)
    {
        var result = await orders.PlaceAsync(CurrentUserId, discountCode);
        if (!result.Ok)
        {
            TempData["FlashError"] = string.Join(" • ", result.Errors);
            return RedirectToAction("Index", "Cart", new { code = discountCode });
        }
        TempData["Flash"] = "Order placed successfully!";
        return RedirectToAction(nameof(Confirmation), new { id = result.Order!.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await orders.GetAsync(id);
        if (order is null || order.UserId != CurrentUserId) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Index()
    {
        var list = await orders.GetForUserAsync(CurrentUserId);
        return View(list);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await orders.GetAsync(id);
        if (order is null || order.UserId != CurrentUserId) return NotFound();
        return View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var (ok, error) = await orders.CancelByCustomerAsync(CurrentUserId, id);
        if (!ok) TempData["FlashError"] = error;
        else TempData["Flash"] = "Order cancelled — stock restored.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
