using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Reviews/{action=Index}/{id?}")]
public class ReviewsController(IReviewService reviews) : Controller
{
    public async Task<IActionResult> Index() => View(await reviews.GetPendingAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        await reviews.ApproveAsync(id);
        TempData["Flash"] = "Review approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await reviews.DeleteAsync(id);
        TempData["Flash"] = "Review removed.";
        return RedirectToAction(nameof(Index));
    }
}
