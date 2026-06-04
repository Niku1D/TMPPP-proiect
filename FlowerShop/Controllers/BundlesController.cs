using FlowerShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

/// <summary>
/// Showcases the S5 Composite Pattern: displays pre-configured FlowerBundles
/// (bouquets and gift sets composed of individual FlowerLeaf items).
/// </summary>
public class BundlesController(IBundleService bundles) : Controller
{
    public async Task<IActionResult> Index()
    {
        var featured = await bundles.GetFeaturedBundlesAsync();
        return View(featured);
    }
}

