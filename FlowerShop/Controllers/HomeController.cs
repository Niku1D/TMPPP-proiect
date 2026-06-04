using System.Diagnostics;
using FlowerShop.Models;
using FlowerShop.Models.ViewModels;
using FlowerShop.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

public class HomeController(IProductService products) : Controller
{
    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Featured = await products.GetFeaturedAsync(4),
            Recent = await products.GetRecentAsync(6),
            Categories = await products.CategoriesAsync()
        };
        return View(vm);
    }

    public IActionResult About() => View();
    public IActionResult Contact() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Contact(string name, string email, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            TempData["FlashError"] = "Please fill in every field.";
            return RedirectToAction(nameof(Contact));
        }
        TempData["Flash"] = $"Thanks, {name.Trim()} — we'll be in touch shortly.";
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
