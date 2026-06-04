using FlowerShop.Data;
using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdAsync(int id) => db.Users.FindAsync(id).AsTask();

    public async Task AddAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        db.Users.Update(user);
        await db.SaveChangesAsync();
    }

    public Task<bool> EmailExistsAsync(string email) =>
        db.Users.AnyAsync(u => u.Email == email);

    public Task<int> CountCustomersAsync() =>
        db.Users.CountAsync(u => u.Role == UserRole.Customer);
}
