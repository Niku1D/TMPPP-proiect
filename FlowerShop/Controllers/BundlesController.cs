using FlowerShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;


public class BundlesController(IBundleService bundles) : Controller
{
    public async Task<IActionResult> Index()
    {
        var featured = await bundles.GetFeaturedBundlesAsync();
        return View(featured);
    }
}

