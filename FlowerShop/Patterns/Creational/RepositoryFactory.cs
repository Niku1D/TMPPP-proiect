using FlowerShop.Repositories;

namespace FlowerShop.Patterns.Creational;

// C1 Factory: single creation point for repository instances.
// Used by code that needs ad-hoc repositories without injecting each one.
public class RepositoryFactory(IServiceProvider services)
{
    public IProductRepository CreateProductRepository() =>
        services.GetRequiredService<IProductRepository>();

    public IOrderRepository CreateOrderRepository() =>
        services.GetRequiredService<IOrderRepository>();

    public IUserRepository CreateUserRepository() =>
        services.GetRequiredService<IUserRepository>();
}
