using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/[action]")]
public class DashboardController : Controller
{
    private readonly IOrderService _orders;
    public DashboardController(IOrderService orders) => _orders = orders;

    [HttpGet("/Admin")]
    [HttpGet("/Admin/Index")]
    public async Task<IActionResult> Index()
    {
        var snapshot = await _orders.GetDashboardAsync();
        return View(snapshot);
    }
}
