using FlowerShop.Repositories;

namespace FlowerShop.Patterns.Creational;


public class RepositoryFactory(IServiceProvider services)
{
    public IProductRepository CreateProductRepository() =>
        services.GetRequiredService<IProductRepository>();

    public IOrderRepository CreateOrderRepository() =>
        services.GetRequiredService<IOrderRepository>();

    public IUserRepository CreateUserRepository() =>
        services.GetRequiredService<IUserRepository>();
}
