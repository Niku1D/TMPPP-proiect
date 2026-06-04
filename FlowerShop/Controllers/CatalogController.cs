using System.Security.Claims;
using FlowerShop.Models.ViewModels;
using FlowerShop.Patterns.Structural;
using FlowerShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

public class CatalogController(
    IProductService products,
    IReviewService reviews,
    IWishlistService wishlist,
    ProductFilterAdapter adapter) : Controller
{
    public async Task<IActionResult> Index()
    {
        var filter = adapter.Adapt(Request.Query);
        var items = await products.SearchAsync(filter);
        var categories = await products.CategoriesAsync();
        return View(new CatalogViewModel
        {
            Products = items,
            Categories = categories,
            Filter = filter,
            SortOptions = products.SortOptions
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var p = await products.GetAsync(id);
        if (p is null || !p.IsActive) return NotFound();

        var reviewsForProduct = await reviews.GetForProductAsync(id);

        var all = await products.SearchAsync(new ProductFilter { CategoryId = p.CategoryId });
        var related = all.Where(x => x.Id != id).Take(4).ToList();

        var inWishlist = false;
        var canReview = false;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            inWishlist = await wishlist.ContainsAsync(userId, id);
            canReview = await reviews.UserCanReviewAsync(userId, id);
        }

        return View(new ProductDetailsViewModel
        {
            Product = p,
            Reviews = reviewsForProduct,
            Related = related,
            InWishlist = inWishlist,
            CanReview = canReview
        });
    }
}
