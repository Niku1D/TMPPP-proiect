using System.Security.Claims;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

[Authorize]
public class ReviewsController(IReviewService reviews) : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int productId, int rating, string comment)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var (ok, error) = await reviews.SubmitAsync(userId, productId, rating, comment);
        if (!ok) TempData["FlashError"] = error;
        else TempData["Flash"] = "Thank you for your review!";
        return RedirectToAction("Details", "Catalog", new { id = productId });
    }
}
