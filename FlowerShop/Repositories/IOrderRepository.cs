using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;

namespace FlowerShop.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetByUserAsync(int userId);
    Task<List<Order>> GetAllAsync(OrderStatus? statusFilter = null);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task<int> CountTodayAsync();
    Task<decimal> RevenueTodayAsync();
    Task<List<Order>> GetLatestAsync(int count);
}
