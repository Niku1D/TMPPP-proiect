using System.Security.Claims;
using FlowerShop.Models.ViewModels;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

public class AccountController(IAuthService auth, IOrderService orders, IWishlistService wishlist) : Controller
{
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var (ok, error) = await auth.RegisterAsync(model.Name, model.Email, model.Password);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }
        TempData["Flash"] = "Account created. Please sign in.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var (ok, user, error) = await auth.ValidateCredentialsAsync(model.Email, model.Password);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }
        await auth.SignInAsync(HttpContext, user!);
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await auth.SignOutAsync(HttpContext);
        return RedirectToAction("Index", "Home");
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await auth.GetUserAsync(userId);
        if (user is null) return NotFound();

        var userOrders = await orders.GetForUserAsync(userId);
        var wishlistCount = await wishlist.CountAsync(userId);

        return View(new ProfileViewModel
        {
            Name = user.Name,
            Email = user.Email,
            MemberSince = user.CreatedAt,
            OrderCount = userOrders.Count,
            WishlistCount = wishlistCount
        });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var (ok, error) = await auth.UpdateProfileAsync(userId, model.Name);
        if (!ok) TempData["FlashError"] = error;
        else TempData["Flash"] = "Profile updated. Please sign in again to refresh your session.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpGet]
    public IActionResult ChangePassword() => View();

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var (ok, error) = await auth.ChangePasswordAsync(userId, model.CurrentPassword, model.NewPassword);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }
        TempData["Flash"] = "Password changed.";
        return RedirectToAction(nameof(Profile));
    }
}
