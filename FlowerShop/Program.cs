using FlowerShop.Data;
using FlowerShop.Patterns.Behavioral;
using FlowerShop.Patterns.Creational;
using FlowerShop.Patterns.Structural;
using FlowerShop.Repositories;
using FlowerShop.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opt =>
{
    opt.Cookie.Name = ".FlowerShop.Session";
    opt.Cookie.HttpOnly = true;
    opt.Cookie.IsEssential = true;
    opt.IdleTimeout = TimeSpan.FromHours(2);
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.AccessDeniedPath = "/Account/Login";
        opt.ExpireTimeSpan = TimeSpan.FromDays(7);
    });
builder.Services.AddAuthorization();


builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<IProductRepository>(sp =>
    new LoggingProductRepository(
        sp.GetRequiredService<ProductRepository>(),
        sp.GetRequiredService<ILogger<LoggingProductRepository>>()));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IDiscountCodeRepository, DiscountCodeRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();


builder.Services.AddScoped<OrderFacade>();
builder.Services.AddSingleton<ProductFilterAdapter>();


builder.Services.AddScoped<RepositoryFactory>();
builder.Services.AddScoped<CartSessionService>();


builder.Services.AddSingleton<IProductSortStrategy, SortByName>();
builder.Services.AddSingleton<IProductSortStrategy, SortByPriceAsc>();
builder.Services.AddSingleton<IProductSortStrategy, SortByPriceDesc>();
builder.Services.AddSingleton<IProductSortStrategy, SortByNewest>();
builder.Services.AddSingleton<IProductSortStrategy, SortByRating>();
builder.Services.AddSingleton<ProductSortStrategyResolver>();


builder.Services.AddScoped<IOrderEventHandler, StockReducerHandler>();
builder.Services.AddScoped<IOrderEventHandler, LowStockCheckerHandler>();


builder.Services.AddSingleton<OrderStateMachine>();


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<IDiscountService, DiscountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();


builder.Services.AddScoped<IBundleService, BundleService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Seed(db);
}

app.Run();
