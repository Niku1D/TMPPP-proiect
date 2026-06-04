using FlowerShop.Models.Enums;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Orders/{action=Index}/{id?}")]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) => _orders = orders;

    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var orders = await _orders.GetAllAsync(status);
        ViewBag.StatusFilter = status;
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orders.GetAsync(id);
        if (order is null) return NotFound();
        ViewBag.NextStates = await _orders.NextStatesAsync(id);
        return View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus newStatus)
    {
        var (ok, error) = await _orders.AdvanceStatusAsync(id, newStatus);
        if (!ok) TempData["FlashError"] = error;
        else TempData["Flash"] = $"Order updated to {newStatus}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
