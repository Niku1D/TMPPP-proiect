using System.Security.Claims;
using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;
using FlowerShop.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace FlowerShop.Services;

public interface IAuthService
{
    Task<(bool ok, string? error)> RegisterAsync(string name, string email, string password);
    Task<(bool ok, User? user, string? error)> ValidateCredentialsAsync(string email, string password);
    Task SignInAsync(HttpContext ctx, User user);
    Task SignOutAsync(HttpContext ctx);
    Task<(bool ok, string? error)> UpdateProfileAsync(int userId, string name);
    Task<(bool ok, string? error)> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<User?> GetUserAsync(int userId);
}

public class AuthService(IUserRepository users) : IAuthService
{
    public async Task<(bool ok, string? error)> RegisterAsync(string name, string email, string password)
    {
        if (await users.EmailExistsAsync(email))
            return (false, "An account with that email already exists.");

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.Customer,
            CreatedAt = DateTime.UtcNow
        };
        await users.AddAsync(user);
        return (true, null);
    }

    public async Task<(bool ok, User? user, string? error)> ValidateCredentialsAsync(string email, string password)
    {
        var user = await users.GetByEmailAsync(email);
        if (user is null) return (false, null, "Invalid email or password.");
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return (false, null, "Invalid email or password.");
        return (true, user, null);
    }

    public async Task SignInAsync(HttpContext ctx, User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = true });
    }

    public Task SignOutAsync(HttpContext ctx) =>
        ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    public async Task<(bool ok, string? error)> UpdateProfileAsync(int userId, string name)
    {
        var user = await users.GetByIdAsync(userId);
        if (user is null) return (false, "User not found.");
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        user.Name = name.Trim();
        await users.UpdateAsync(user);
        return (true, null);
    }

    public async Task<(bool ok, string? error)> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await users.GetByIdAsync(userId);
        if (user is null) return (false, "User not found.");
        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            return (false, "Current password is incorrect.");
        if (newPassword.Length < 6) return (false, "Password must be at least 6 characters.");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await users.UpdateAsync(user);
        return (true, null);
    }

    public Task<User?> GetUserAsync(int userId) => users.GetByIdAsync(userId);
}
