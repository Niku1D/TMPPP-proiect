# FlowerShop — Project Reference Documentation
## ASP.NET Core MVC Flower Shop Management System
### (Documentation for Report Generation — TMPP Course, UTM)

---

## OVERVIEW

This project is a **full-stack web application** built with **ASP.NET Core MVC (.NET 9)** that implements a flower shop management system. The platform serves two audiences: customers who browse a floral product catalog, manage a cart, place orders, write reviews, and curate a wishlist; and administrators who manage the product catalog, process orders, and configure discount codes.

The primary academic focus of the project is the **implementation of 12 classic Gang of Four (GoF) design patterns** in a real-world ASP.NET Core MVC application, demonstrating how each pattern solves a concrete architectural problem in the context of an e-commerce system.

The application connects to a **PostgreSQL database** via **Entity Framework Core** and uses **cookie-based authentication** with role differentiation (`Customer` / `Admin`). The frontend is rendered with **Razor Views** and **Bootstrap 5** — no JavaScript frameworks are used.

---

## TECHNOLOGY STACK

| Component | Technology |
|-----------|-----------|
| **Framework** | .NET 9, ASP.NET Core MVC |
| **Language** | C# (nullable reference types enabled) |
| **Database** | PostgreSQL |
| **ORM** | Entity Framework Core 9 + Npgsql provider |
| **Authentication** | ASP.NET Core Cookie Authentication (manual, no Identity) |
| **Password Hashing** | BCrypt.Net-Next |
| **Frontend** | Razor Views (.cshtml), Bootstrap 5, Bootstrap Icons |
| **Session** | ASP.NET Core Distributed Memory Cache (server-side session) |
| **Build** | MSBuild / dotnet CLI |
| **Architecture** | Repository → Service → Controller (3-tier layered) |

---

## ACTORS

| Actor | Description |
|-------|-------------|
| **Guest** | Unauthenticated visitor — can browse the catalog, view product details, and see the home page |
| **Customer** | Registered and logged-in user — can use the cart, wishlist, place orders, leave reviews |
| **Admin** | Shop administrator — full access to product/order/category/discount management via the admin panel |

---

## USE CASES

| ID | Name | Actor(s) | Summary |
|----|------|----------|---------|
| UC-01 | View Home Page | Guest, Customer | Landing page with featured products, newest arrivals, and category grid |
| UC-02 | Browse Catalog | Guest, Customer | Paginated product list with filter form: category, color, price range, text search, in-stock only, featured only; sort by name, price asc/desc, newest, top-rated |
| UC-03 | View Product Details | Guest, Customer | Product page: name, description, SKU, price, stock status, color, category, average rating, all reviews, related products in the same category; wishlist toggle button |
| UC-04 | Register | Guest | Name + email + password → account created → redirect to catalog |
| UC-05 | Login / Logout | Customer, Admin | Email + password → authenticated cookie session; logout destroys session |
| UC-06 | Add to Cart | Customer | Add product with quantity from product detail page; if already in cart, quantity accumulates (session-backed) |
| UC-07 | View & Edit Cart | Customer | See all cart lines with product names, unit prices, subtotals, total; edit individual quantity or remove item; apply discount code to preview discount amount |
| UC-08 | Place Order | Customer | Optional discount code → validation chain → build order → persist → fire observer handlers → clear cart → redirect to confirmation page |
| UC-09 | Order Confirmation | Customer | Shows order ID, total, discount breakdown, list of items ordered |
| UC-10 | My Orders | Customer | Chronological list of own orders: date, status badge, total; link to each order's details |
| UC-11 | Order Details (Customer) | Customer | Full item list with quantities and prices; cancel button (Pending orders only) |
| UC-12 | Cancel Order | Customer | Customer may cancel their own Pending order; stock is restored automatically |
| UC-13 | Submit Review | Customer | 1–5 star rating + comment on a product; only one review per customer per product; only available if the customer has purchased the product |
| UC-14 | Wishlist | Customer | Toggle product in/out of wishlist from any product page; view wishlist; move item to cart; remove item |
| UC-15 | About / Contact | Guest, Customer | Static About page; Contact form with name + email + message (no back-end processing — flash confirmation only) |
| UC-16 | Admin — Dashboard | Admin | KPI cards: orders today, revenue today, total customers, total products; low-stock alert table (< 5 units); last 8 orders table |
| UC-17 | Admin — Manage Products | Admin | Full CRUD: create, edit, delete products; duplicate product using Prototype pattern (pre-fills a copy with "(Copy)" suffix) |
| UC-18 | Admin — Manage Categories | Admin | Create, edit, delete product categories (name, description, Bootstrap icon class) |
| UC-19 | Admin — View All Orders | Admin | Paginated table of all orders filterable by status; click row for details |
| UC-20 | Admin — Update Order Status | Admin | Advance order through state machine: Pending→Processing→Shipped→Delivered/Cancelled; illegal transitions are blocked |
| UC-21 | Admin — Manage Discount Codes | Admin | Create, edit, delete discount codes; each code has: percentage, minimum order total, expiry date, max uses |
| UC-22 | Admin — Manage Reviews | Admin | View all reviews; approve or delete flagged reviews |

---

## DATA MODEL

```
User          { Id, Name, Email, PasswordHash, Role (Customer/Admin), CreatedAt,
                Cart→Cart (1:1), Orders→Order[] }

Category      { Id, Name, Description, Icon }

Product       { Id, Name, Description, Price, Stock, Color, ImageUrl, Sku,
                IsFeatured, IsActive, CreatedAt, CategoryId→Category,
                Reviews→Review[] }
                [NotMapped] AverageRating, ReviewCount

Cart          { Id, UserId→User (unique), Items→CartItem[] }

CartItem      { Id, CartId→Cart, ProductId→Product, Quantity }

Order         { Id, UserId→User, Status (enum), Subtotal, DiscountAmount, TotalPrice,
                DiscountCodeId?→DiscountCode, CreatedAt, Items→OrderItem[] }

OrderItem     { Id, OrderId→Order, ProductId→Product, Quantity, UnitPrice }

Review        { Id, ProductId→Product, UserId→User, Rating (1–5), Comment,
                IsApproved, CreatedAt }

WishlistItem  { Id, UserId→User, ProductId→Product }
               [Unique index on (UserId, ProductId)]

DiscountCode  { Id, Code (unique), Percentage, MinOrderTotal, ExpiresAt?,
                IsActive, UsageCount, MaxUses }
```

**EF Core relationship summary:**
- `User` ↔ `Cart` — one-to-one (cascade delete on Cart)
- `Cart` → `CartItem[]` — one-to-many (cascade delete)
- `CartItem` → `Product` — restrict delete
- `User` → `Order[]` — one-to-many (restrict delete)
- `Order` → `OrderItem[]` — one-to-many (cascade delete)
- `OrderItem` → `Product` — restrict delete
- `Order` → `DiscountCode?` — set null on delete
- `Product` → `Category` — restrict delete
- `Review` → `Product` — cascade delete
- `Review` → `User` — cascade delete
- `WishlistItem` → `User` — cascade delete
- `WishlistItem` → `Product` — cascade delete

---

## PROJECT STRUCTURE

```
FlowerShop/
├── Controllers/
│   ├── HomeController.cs           # Landing page, About, Contact
│   ├── CatalogController.cs        # Product catalog + product details
│   ├── CartController.cs           # Cart view, add, update, remove, apply discount code
│   ├── OrderController.cs          # Place, Confirmation, My Orders, Details, Cancel
│   ├── AccountController.cs        # Register, Login, Logout, Profile
│   ├── ReviewsController.cs        # Submit review
│   ├── WishlistController.cs       # Wishlist index, toggle, remove, move to cart
│   └── Admin/
│       ├── DashboardController.cs  # Admin dashboard KPIs
│       ├── ProductsController.cs   # Admin product CRUD + Duplicate action
│       ├── OrdersController.cs     # Admin orders list + status update
│       ├── CategoriesController.cs # Admin category CRUD
│       ├── DiscountsController.cs  # Admin discount code CRUD
│       └── ReviewsController.cs    # Admin review moderation
├── Models/
│   ├── Entities/
│   │   ├── User.cs, Category.cs, Product.cs
│   │   ├── Cart.cs, CartItem.cs
│   │   ├── Order.cs, OrderItem.cs
│   │   ├── Review.cs, WishlistItem.cs, DiscountCode.cs
│   ├── ViewModels/
│   │   ├── HomeViewModel.cs, CatalogViewModel.cs, ProductDetailsViewModel.cs
│   │   ├── CartPageViewModel.cs, ProductFormViewModel.cs
│   │   ├── LoginViewModel.cs, RegisterViewModel.cs, ProfileViewModels.cs
│   │   ├── CategoryFormViewModel.cs, DiscountFormViewModel.cs
│   └── Enums/
│       ├── OrderStatus.cs          # Pending, Processing, Shipped, Delivered, Cancelled
│       └── UserRole.cs             # Customer, Admin
├── Patterns/
│   ├── Creational/
│   │   ├── RepositoryFactory.cs    # C1 Factory
│   │   ├── OrderBuilder.cs         # C2 Builder
│   │   ├── CartSessionService.cs   # C3 Singleton-per-request
│   │   └── ProductTemplate.cs      # C4 Prototype
│   ├── Structural/
│   │   ├── ProductFilter.cs        # Filter value object (used with S4)
│   │   ├── ProductFilterAdapter.cs # S4 Adapter
│   │   ├── LoggingProductRepository.cs  # S3 Decorator
│   │   └── OrderFacade.cs          # S2 Facade
│   └── Behavioral/
│       ├── IProductSortStrategy.cs # B1 Strategy + all concrete implementations + resolver
│       ├── IOrderEventHandler.cs   # B2 Observer (interface + concrete handlers)
│       ├── OrderStateMachine.cs    # B3 State
│       └── OrderValidationChain.cs # B4 Chain of Responsibility
├── Repositories/
│   ├── IProductRepository.cs + ProductRepository.cs
│   ├── IOrderRepository.cs + OrderRepository.cs
│   ├── IUserRepository.cs + UserRepository.cs
│   ├── IReviewRepository.cs + ReviewRepository.cs
│   ├── IWishlistRepository.cs + WishlistRepository.cs
│   ├── IDiscountCodeRepository.cs + DiscountCodeRepository.cs
│   └── ICategoryRepository.cs + CategoryRepository.cs
├── Services/
│   ├── AuthService.cs, ProductService.cs, OrderService.cs
│   ├── CartService.cs, ReviewService.cs, WishlistService.cs
│   ├── DiscountService.cs, CategoryService.cs
├── Data/
│   ├── AppDbContext.cs             # EF Core DbContext with all DbSets + model configuration
│   └── SeedData.cs                 # Startup seeding: admin user, 2 sample customers,
│                                   # 11 categories, 30 products, 3 discount codes, 5 reviews
├── Migrations/                     # EF Core migration files
├── Diagrams/                       # .drawio UML diagrams (one per pattern)
└── Views/
    ├── Home/        (Index, About, Contact)
    ├── Catalog/     (Index — catalog+filter, Details — product page)
    ├── Cart/        (Index)
    ├── Order/       (Confirmation, Index — my orders, Details)
    ├── Account/     (Login, Register, Profile)
    ├── Wishlist/    (Index)
    ├── Dashboard/   (Index — admin dashboard)
    ├── Products/    (admin CRUD views)
    ├── Orders/      (admin orders list + details)
    ├── Categories/  (admin CRUD views)
    ├── Discounts/   (admin CRUD views)
    ├── Reviews/     (admin moderation)
    └── Shared/      (_Layout.cshtml, _ValidationScriptsPartial.cshtml, etc.)
```

---

## DESIGN PATTERNS (12 total)

### CREATIONAL PATTERNS (4)

---

#### C1 — Factory Pattern: `RepositoryFactory`

**File**: `Patterns/Creational/RepositoryFactory.cs`  
**Problem solved**: Code that needs ad-hoc access to repository instances — without injecting every repository in its constructor — would otherwise depend directly on the DI container or create repositories manually, violating the Dependency Inversion Principle.

**Participants**:
- **Factory**: `RepositoryFactory` — resolves `IProductRepository`, `IOrderRepository`, and `IUserRepository` from `IServiceProvider`; acts as a single, typed creation point for core repositories

**How it works**:  
`RepositoryFactory` is registered as a scoped service. Any class can inject the factory and call `CreateProductRepository()` / `CreateOrderRepository()` / `CreateUserRepository()` to receive a fully configured, DI-wired repository instance without referencing `IServiceProvider` directly.

```csharp
public class RepositoryFactory(IServiceProvider services)
{
    public IProductRepository CreateProductRepository() =>
        services.GetRequiredService<IProductRepository>();

    public IOrderRepository CreateOrderRepository() =>
        services.GetRequiredService<IOrderRepository>();

    public IUserRepository CreateUserRepository() =>
        services.GetRequiredService<IUserRepository>();
}
```

---

#### C2 — Builder Pattern: `OrderBuilder`

**File**: `Patterns/Creational/OrderBuilder.cs`  
**Problem solved**: Creating an `Order` from a cart involves multiple steps — iterating cart items, snapshotting unit prices, applying an optional discount code, computing subtotal/discount/total, and setting initial status. Doing this inline in service code is fragile and hard to test.

**Participants**:
- **Builder**: `OrderBuilder` — fluent API: `ForUser(int)`, `WithItems(IEnumerable<CartItem>)`, `WithStatus(OrderStatus)`, `WithDiscount(DiscountCode?)`, `Build()` → `Order`
- **Director**: `OrderFacade.PlaceOrderAsync()` — calls builder methods in sequence

**How it works**:  
Each builder method sets internal state and returns `this` for chaining. `Build()` validates required fields (non-zero user ID, at least one item), then computes financial fields:
- `subtotal` = sum of `UnitPrice × Quantity` for all items
- `discount` = `subtotal × Percentage / 100` if `subtotal >= MinOrderTotal`, else 0
- `total` = `max(0, subtotal − discount)`

The resulting `Order` object is fully consistent and ready to persist.

```csharp
var order = new OrderBuilder()
    .ForUser(userId)
    .WithItems(cartItems)
    .WithDiscount(discount)
    .Build();
```

---

#### C3 — Singleton Pattern: `CartSessionService`

**File**: `Patterns/Creational/CartSessionService.cs`  
**Problem solved**: Cart data must persist across HTTP requests for a user's session without requiring a database round-trip on every page load. A new instance on every call would lose in-memory state; a global singleton would mix up carts between users.

**Participants**:
- **Singleton-per-request**: `CartSessionService` — registered as `AddScoped` in DI (one instance per HTTP request); internally caches the deserialized `List<CartLine>` in a `_lines` field to avoid re-deserializing the session JSON more than once per request

**How it works**:  
On first access within a request, `Load()` reads the session key `"cart"`, deserializes the JSON into `List<CartLine>`, and caches it in `_lines`. All subsequent `Add`, `UpdateQuantity`, `Remove`, and `Clear` operations work on the in-memory list and then call `Save()` which re-serializes back to the session. Scoped DI registration guarantees: one instance per request (Singleton semantics within the request lifetime), different users never share state.

```csharp
public void Add(int productId, int quantity)
{
    var lines = Load();   // returns cached _lines
    var existing = lines.FirstOrDefault(l => l.ProductId == productId);
    if (existing is null) lines.Add(new CartLine { ProductId = productId, Quantity = quantity });
    else existing.Quantity += quantity;
    Save();               // persists back to session
}
```

---

#### C4 — Prototype Pattern: `ProductTemplate`

**File**: `Patterns/Creational/ProductTemplate.cs`  
**Problem solved**: When an admin wants to create a new product similar to an existing one, re-entering every field is tedious. The system should allow cloning an existing product as a starting template.

**Participants**:
- **Prototype**: `ProductTemplate` — wraps a source `Product` and exposes a `Clone()` method that produces a new independent `Product` instance with all fields copied, `Id = 0` (new entity), `Stock = 0`, and `Name` suffixed with `" (Copy)"`
- **Client**: `Admin/ProductsController.Duplicate()` — creates `ProductTemplate(source)`, calls `Clone()`, persists the clone, and redirects to its edit page

**How it works**:  
```csharp
// ProductsController.Duplicate action
var template = new ProductTemplate(source);
var clone = template.Clone();    // Id=0, Stock=0, Name+=" (Copy)"
await products.CreateAsync(clone);
TempData["Flash"] = $"Duplicated '{source.Name}'.";
return RedirectToAction(nameof(Edit), new { id = clone.Id });
```
The admin is immediately taken to the edit form of the cloned product to make adjustments (rename, set stock, update price, etc.) before it goes live.

---

### STRUCTURAL PATTERNS (4)

---

#### S1 — Repository Pattern

**Files**: `Repositories/I*Repository.cs` + `Repositories/*Repository.cs`  
**Problem solved**: Controllers and services must not contain raw LINQ-to-EF queries or directly reference `AppDbContext`. Data access logic must be centralized and swappable.

**Participants**:
- **Repository interfaces**: `IProductRepository`, `IOrderRepository`, `IUserRepository`, `IReviewRepository`, `IWishlistRepository`, `IDiscountCodeRepository`, `ICategoryRepository` — each defines only the operations relevant to its aggregate
- **EF Core implementations**: concrete classes that inject `AppDbContext` and implement all interface methods using LINQ + EF

**Key `IProductRepository` operations**:
- `GetAllAsync(ProductFilter?)` — filtered, sortable product list
- `GetByIdAsync(int)` → `Product?`
- `AddAsync(Product)`, `UpdateAsync(Product)`, `DeleteAsync(int)`
- `GetLowStockAsync(int threshold)` → `List<Product>`
- `GetFeaturedAsync(int take)`, `GetRecentAsync(int take)`
- `GetCategoriesAsync()` → `List<Category>`

**Key `IOrderRepository` operations**:
- `GetByIdAsync(int)` — includes `Items`, `User`, `DiscountCode`
- `GetByUserAsync(int userId)`, `GetAllAsync(OrderStatus?)`
- `AddAsync(Order)`, `UpdateAsync(Order)`
- `CountTodayAsync()`, `RevenueTodayAsync()`, `GetLatestAsync(int)`

`AppDbContext` is never accessed outside the repository layer.

---

#### S2 — Facade Pattern: `OrderFacade`

**File**: `Patterns/Structural/OrderFacade.cs`  
**Problem solved**: Placing an order involves many steps that span multiple subsystems. Exposing all of them to the controller or service would create tight coupling and duplicated orchestration logic. Cancelling also requires coordinated restocking.

**Participants**:
- **Facade**: `OrderFacade` — provides two operations: `PlaceOrderAsync(userId, discountCode)` → `OrderResult` and `CancelByCustomerAsync(userId, orderId)` → `(bool ok, string? error)`
- **Subsystems hidden behind facade**: `CartSessionService` (C3), `OrderValidationChain` (B4), `DiscountService`, `OrderBuilder` (C2), `IOrderRepository`, `IProductRepository`, `IDiscountCodeRepository`, `IOrderEventHandler[]` (B2)

**`PlaceOrderAsync` pipeline**:
1. Resolve cart lines into `List<CartItem>` with full product data
2. Build and execute validation chain: `UserValidationHandler` → `CartNotEmptyHandler` → `StockValidationHandler` (B4)
3. Validate discount code via `DiscountService`
4. Build `Order` with `OrderBuilder` (C2)
5. Persist via `IOrderRepository.AddAsync`
6. Increment discount usage counter
7. Fire all `IOrderEventHandler` implementations (B2): `StockReducerHandler`, `LowStockCheckerHandler`
8. Clear session cart (C3)
9. Return `OrderResult.Success(order)`

```csharp
// OrderFacade.PlaceOrderAsync — simplified
await userHandler.HandleAsync(ctx);
if (!ctx.IsValid) return OrderResult.Failure(ctx.Errors);
var order = new OrderBuilder().ForUser(userId).WithItems(cartItems).WithDiscount(discount).Build();
await orders.AddAsync(order);
foreach (var h in eventHandlers)
    await h.HandleOrderPlacedAsync(order);
cart.Clear();
return OrderResult.Success(order);
```

---

#### S3 — Decorator Pattern: `LoggingProductRepository`

**File**: `Patterns/Structural/LoggingProductRepository.cs`  
**Problem solved**: Structured logging of every `IProductRepository` call (including parameter values and result counts) should be added without modifying `ProductRepository` itself, preserving the Open/Closed Principle.

**Participants**:
- **Component interface**: `IProductRepository`
- **Concrete Component**: `ProductRepository` (EF Core implementation)
- **Decorator**: `LoggingProductRepository` — implements `IProductRepository`; holds an `_inner: IProductRepository` reference; each method logs entry parameters, delegates to `_inner`, then logs the result

**DI wiring** (in `Program.cs`):
```csharp
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<IProductRepository>(sp =>
    new LoggingProductRepository(
        sp.GetRequiredService<ProductRepository>(),
        sp.GetRequiredService<ILogger<LoggingProductRepository>>()));
```
All consumers receive the decorated version transparently; no consumer knows logging is happening.

```csharp
public async Task<List<Product>> GetAllAsync(ProductFilter? filter = null)
{
    _log.LogInformation("ProductRepository.GetAllAsync filter={@Filter}", filter);
    var result = await _inner.GetAllAsync(filter);
    _log.LogInformation("ProductRepository.GetAllAsync returned {Count} products", result.Count);
    return result;
}
```

---

#### S4 — Adapter Pattern: `ProductFilterAdapter`

**File**: `Patterns/Structural/ProductFilterAdapter.cs`  
**Problem solved**: The catalog controller receives filter criteria as raw HTTP query string parameters (strings). The repository layer expects a strongly-typed `ProductFilter` object. Inline parsing in the controller would mix concerns and make testing harder.

**Participants**:
- **Target**: `ProductFilter` — strongly-typed POCO with nullable fields: `CategoryId`, `Color`, `MinPrice`, `MaxPrice`, `Sort`, `Search`, `OnlyFeatured`, `OnlyInStock`
- **Adaptee**: `IQueryCollection` — raw ASP.NET Core HTTP query string bag
- **Adapter**: `ProductFilterAdapter.Adapt(IQueryCollection query)` → `ProductFilter`

**How it works**:  
`ProductFilterAdapter` is registered as `AddSingleton`. `CatalogController.Index()` calls `adapter.Adapt(Request.Query)` at the start of every request. The adapter safely parses each query parameter (using `int.TryParse`, `decimal.TryParse`, string null/whitespace checks) and populates the filter object. The controller never touches the raw query string again.

```csharp
// CatalogController.Index
var filter = adapter.Adapt(Request.Query);   // S4 Adapter
var items  = await products.SearchAsync(filter);
```

---

### BEHAVIORAL PATTERNS (4)

---

#### B1 — Strategy Pattern: `IProductSortStrategy`

**File**: `Patterns/Behavioral/IProductSortStrategy.cs`  
**Problem solved**: Products can be sorted in multiple ways (name, price ascending/descending, newest, top-rated). Hardcoding `if (sort == "price_asc") ... else if ...` chains in the service violates Open/Closed and makes adding new sort criteria require editing existing code.

**Participants**:
- **Strategy interface**: `IProductSortStrategy` — `string Key`, `string Label`, `IEnumerable<Product> Sort(IEnumerable<Product>)`
- **Concrete strategies**:
  - `SortByName` — `OrderBy(p => p.Name)`
  - `SortByPriceAsc` — `OrderBy(p => p.Price)`
  - `SortByPriceDesc` — `OrderByDescending(p => p.Price)`
  - `SortByNewest` — `OrderByDescending(p => p.CreatedAt)`
  - `SortByRating` — `OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.ReviewCount)`
- **Resolver**: `ProductSortStrategyResolver` — injected with all registered `IProductSortStrategy` instances; `Resolve(key)` returns the matching strategy or falls back to `SortByName`
- **Context**: `ProductService.SearchAsync()` — calls `sortResolver.Resolve(filter.Sort)` then `sorter.Sort(items)`

**How it works**:  
All five strategies are registered as singletons:
```csharp
builder.Services.AddSingleton<IProductSortStrategy, SortByName>();
builder.Services.AddSingleton<IProductSortStrategy, SortByPriceAsc>();
// ...
```
`ProductSortStrategyResolver` receives them all via `IEnumerable<IProductSortStrategy>` injection and builds a dictionary keyed by `Key`. Strategy is selected at runtime from the `?sort=` query parameter. Adding a new sort order requires only implementing the interface and registering it — no existing code changes.

---

#### B2 — Observer Pattern: `IOrderEventHandler`

**File**: `Patterns/Behavioral/IOrderEventHandler.cs`  
**Problem solved**: After an order is placed, multiple post-order side effects must occur (stock reduction, low-stock alerting). Embedding this logic directly in the order placement code couples unrelated concerns and makes the effects hard to extend or remove independently.

**Participants**:
- **Observer interface**: `IOrderEventHandler` — single method `Task HandleOrderPlacedAsync(Order order)`
- **Concrete Observers**:
  - `StockReducerHandler` — iterates all `OrderItem`s, decrements each product's `Stock` by the ordered quantity (floors at 0), and logs the reduction
  - `LowStockCheckerHandler` — after reduction, checks if `Stock < 5`; if so, logs a `Warning` with product name, ID, and remaining stock
- **Subject** (publisher): `OrderFacade.PlaceOrderAsync()` — iterates `IEnumerable<IOrderEventHandler>` and calls each handler after the order is persisted

**DI registration**:
```csharp
builder.Services.AddScoped<IOrderEventHandler, StockReducerHandler>();
builder.Services.AddScoped<IOrderEventHandler, LowStockCheckerHandler>();
```
Adding a new post-order action (e.g., send confirmation email) requires only implementing `IOrderEventHandler` and registering it — zero changes to `OrderFacade`.

---

#### B3 — State Pattern: `OrderStateMachine`

**File**: `Patterns/Behavioral/OrderStateMachine.cs`  
**Problem solved**: An `Order` can only move through a defined set of statuses in a defined sequence. Without explicit state machine logic, illegal transitions (e.g., `Delivered → Processing`) are possible, corrupting order lifecycle data.

**Participants**:
- **State machine**: `OrderStateMachine` — registered as `AddSingleton`; holds a static `Dictionary<OrderStatus, HashSet<OrderStatus>> Allowed` defining all legal transitions
- **State transitions**:
  ```
  Pending    → Processing, Cancelled
  Processing → Shipped, Cancelled
  Shipped    → Delivered
  Delivered  → (terminal — no transitions)
  Cancelled  → (terminal — no transitions)
  ```
- **Key methods**: `CanTransition(from, to)`, `NextStates(from)`, `Transition(ref current, next)` — throws `InvalidOperationException` on illegal transitions
- **Context**: `OrderService.AdvanceStatusAsync()` — calls `state.CanTransition()` before committing; `Admin/OrdersController` passes available next states to the view via `ViewBag.NextStates`

```csharp
if (!state.CanTransition(order.Status, newStatus))
    return (false, $"Cannot move from {order.Status} to {newStatus}.");
state.Transition(ref status, newStatus);
order.Status = status;
await orders.UpdateAsync(order);
```

---

#### B4 — Chain of Responsibility Pattern: `OrderValidationChain`

**File**: `Patterns/Behavioral/OrderValidationChain.cs`  
**Problem solved**: Before placing an order, several independent validations must pass (user exists, cart is not empty, all items have sufficient stock). Each validation is a distinct business rule that should be independent and composable, not a single method with nested conditions.

**Participants**:
- **Abstract Handler**: `OrderValidationHandler` — base class with `LinkWith(next)` chaining method, `HandleAsync(ValidationContext)` (calls `ValidateAsync`, then passes to `_next` only if valid), and abstract `ValidateAsync(ValidationContext)`
- **Context**: `ValidationContext` — carries `UserId`, `List<CartItem>`, and accumulates `List<string> Errors`; `IsValid` is `true` iff `Errors.Count == 0`
- **Concrete Handlers**:
  - `UserValidationHandler` — checks that the user exists in the database; adds error "You must be signed in" if null
  - `CartNotEmptyHandler` — checks `ctx.Items.Count > 0`; adds error "Your cart is empty" if not
  - `StockValidationHandler` — for every cart item, verifies the product exists and `Stock >= Quantity`; adds specific per-product error messages on failure
- **Director**: `OrderFacade.PlaceOrderAsync()` — builds and executes the chain:

```csharp
var userHandler  = new UserValidationHandler(users);
var cartHandler  = new CartNotEmptyHandler();
var stockHandler = new StockValidationHandler(products);
userHandler.LinkWith(cartHandler).LinkWith(stockHandler);

await userHandler.HandleAsync(ctx);
if (!ctx.IsValid) return OrderResult.Failure(ctx.Errors);
```
The chain stops at the first failing handler; each handler has no knowledge of the others.

---

## ORDER PLACEMENT — FULL FLOW

When the customer clicks "Place Order":

```
CartController / OrderController.Place(discountCode)
  │
  └─► OrderService.PlaceAsync(userId, discountCode)
        │
        └─► OrderFacade.PlaceOrderAsync(userId, discountCode)   [S2 FACADE]
              │
              ├─ Resolve cart lines from CartSessionService     [C3 SINGLETON]
              │   └─ foreach CartLine: load Product from IProductRepository  [S1 REPOSITORY]
              │
              ├─ Build ValidationContext { UserId, CartItems }
              ├─ UserValidationHandler.HandleAsync(ctx)          [B4 CHAIN]
              │   └─► CartNotEmptyHandler
              │         └─► StockValidationHandler
              │               (stops chain on first failure)
              │
              ├─ if !ctx.IsValid → return OrderResult.Failure(errors)
              │
              ├─ DiscountService.ValidateAsync(code, subtotal)
              │   └─ checks: code exists, IsActive, not expired, UsageCount < MaxUses,
              │              subtotal >= MinOrderTotal
              │
              ├─ new OrderBuilder()                              [C2 BUILDER]
              │   .ForUser(userId)
              │   .WithItems(cartItems)
              │   .WithDiscount(discount)
              │   .Build()   ← computes Subtotal, DiscountAmount, TotalPrice
              │
              ├─ IOrderRepository.AddAsync(order)               [S1 REPOSITORY]
              │
              ├─ IDiscountCodeRepository.IncrementUsageAsync()
              │
              ├─ foreach IOrderEventHandler:                     [B2 OBSERVER]
              │   ├─ StockReducerHandler.HandleOrderPlacedAsync(order)
              │   │   └─ product.Stock -= item.Quantity  (per item)
              │   └─ LowStockCheckerHandler.HandleOrderPlacedAsync(order)
              │       └─ if product.Stock < 5 → log WARNING
              │
              ├─ CartSessionService.Clear()                      [C3 SINGLETON]
              │
              └─ return OrderResult.Success(order)

OrderController
  └─ redirect to Order/Confirmation/{orderId}
```

---

## ADMIN STATUS UPDATE — STATE MACHINE FLOW

When admin changes order status:

```
Admin/OrdersController.UpdateStatus(id, newStatus)
  │
  └─► OrderService.AdvanceStatusAsync(orderId, newStatus)
        │
        ├─ orders.GetByIdAsync(orderId)
        ├─ state.CanTransition(order.Status, newStatus)  [B3 STATE MACHINE]
        │   └─ checks Allowed dictionary:
        │      Pending → {Processing, Cancelled}
        │      Processing → {Shipped, Cancelled}
        │      Shipped → {Delivered}
        │      Delivered → {}  (terminal)
        │      Cancelled → {} (terminal)
        │
        ├─ if !CanTransition → return (false, "Cannot move from X to Y.")
        ├─ state.Transition(ref status, newStatus)  ← throws if illegal
        ├─ order.Status = status
        └─ orders.UpdateAsync(order)
```

---

## CATALOG FILTER + SORT FLOW

When a user applies filters and sorting on the catalog:

```
GET /Catalog?categoryId=1&color=Red&minPrice=10&sort=price_asc

CatalogController.Index()
  │
  ├─ ProductFilterAdapter.Adapt(Request.Query)  [S4 ADAPTER]
  │   └─ safely parses categoryId, color, minPrice, maxPrice,
  │      sort, q, featured, inStock from IQueryCollection
  │   └─ returns ProductFilter { CategoryId=1, Color="Red", MinPrice=10, Sort="price_asc" }
  │
  └─► ProductService.SearchAsync(filter)
        │
        ├─ IProductRepository.GetAllAsync(filter)    [S1 REPOSITORY with S3 DECORATOR logging]
        │   └─ LoggingProductRepository logs call + result count
        │       └─ ProductRepository executes EF Core query with filter conditions
        │
        ├─ ProductSortStrategyResolver.Resolve("price_asc")  [B1 STRATEGY]
        │   └─ returns SortByPriceAsc instance
        │
        └─ SortByPriceAsc.Sort(items) → OrderBy(p => p.Price)
```

---

## FRONTEND — PAGES AND UI

All views use **Bootstrap 5** with Bootstrap Icons. Flash messages are displayed via `TempData["Flash"]` (success, green) and `TempData["FlashError"]` (error, red). No JavaScript frameworks — all interaction via standard HTML forms and query-string navigation.

### Customer-Facing Pages

| Page | Route | Description |
|------|-------|-------------|
| **Home** | `/` | Hero section, featured products grid (4), newest arrivals (6), category cards with icons |
| **Catalog** | `/Catalog` | Product grid with sidebar filter form (category dropdown, color input, min/max price, text search, in-stock checkbox, featured checkbox); sort dropdown; product cards showing image, name, price, rating stars, add-to-cart button |
| **Product Details** | `/Catalog/Details/{id}` | Large product image, full description, SKU, category, color badge, stock indicator, quantity input, add-to-cart button, wishlist heart button; average star rating; all reviews list; related products carousel |
| **Cart** | `/Cart` | Line-item table (product image, name, price, quantity input, subtotal, remove button); order summary panel with subtotal; discount code input + Apply button; preview of discount amount; Proceed to Checkout button |
| **Order Confirmation** | `/Order/Confirmation/{id}` | Success banner, order ID, date, items table, subtotal/discount/total breakdown |
| **My Orders** | `/Order` | Table of all own orders: #ID, date, status badge (color-coded), item count, total; link to details |
| **Order Details** | `/Order/Details/{id}` | Full item list with quantities and prices; status timeline; Cancel Order button (Pending only) |
| **Wishlist** | `/Wishlist` | Grid of saved products; Move to Cart and Remove buttons per item |
| **Login** | `/Account/Login` | Email + password form |
| **Register** | `/Account/Register` | Name + email + password form |
| **About** | `/Home/About` | Static informational page |
| **Contact** | `/Home/Contact` | Name + email + message form (flash confirmation on submit) |

### Admin Panel Pages (all require `[Authorize(Roles = "Admin")]`)

| Page | Route | Description |
|------|-------|-------------|
| **Dashboard** | `/Admin` | KPI cards: orders today, revenue today, total customers, total products; low-stock table (< 5 units); latest 8 orders table with status badges |
| **Products List** | `/Admin/Products` | Full product table: SKU, name, category, price, stock, featured flag; Create / Edit / Delete / Duplicate buttons |
| **Product Form** | `/Admin/Products/Create` `/Admin/Products/Edit/{id}` | Form: name, description, SKU, price, stock, color, image URL, category dropdown, featured toggle |
| **Orders List** | `/Admin/Orders` | All orders table filterable by status (query string); date, customer email, total, status badge; click for details |
| **Order Details (Admin)** | `/Admin/Orders/Details/{id}` | Full order info + item table + status transition buttons (only valid next states shown, powered by `OrderStateMachine.NextStates()`) |
| **Categories** | `/Admin/Categories` | CRUD list + form (name, description, Bootstrap icon class) |
| **Discount Codes** | `/Admin/Discounts` | CRUD list + form (code, percentage, min order total, expiry date, max uses, active toggle); shows usage count |
| **Reviews** | `/Admin/Reviews` | All reviews with product, user, rating, comment; approve/delete actions |

### Navigation (`_Layout.cshtml`)
- **Navbar**: logo / brand name, Catalog link, Cart link (badge with item count from `CartSessionService.ItemCount`), Wishlist link (authenticated only), Login/Register links (unauthenticated) OR user name + Logout + My Orders (authenticated); Admin link visible only for Admin role
- **TempData flash banners**: displayed in layout just below navbar; auto-colored green (success) or red (error)

---

## SEED DATA

The application seeds the following data on first startup (`SeedData.Seed()`):

**Users (3)**:

| Email | Password | Role |
|-------|----------|------|
| `admin@flowershop.local` | `admin123` | Admin |
| `anna@example.com` | `password` | Customer |
| `bob@example.com` | `password` | Customer |

**Categories (11)**: Roses, Tulips, Lilies, Orchids, Sunflowers, Daisies, Bouquets, Vases, Planters, Tools, Accessories

**Products (30)**: Across all 11 categories; real Unsplash image URLs; prices range from €3.20 (single stem tulip) to €89.00 (wedding bouquet); 7 products are flagged as `IsFeatured`; 1 product starts with `Stock = 4` (low-stock example for dashboard)

**Discount Codes (3)**:

| Code | Discount | Min Order | Expiry |
|------|----------|-----------|--------|
| `WELCOME10` | 10% | €0 | None |
| `BLOOM20` | 20% | €50 | 3 months from start |
| `VIP30` | 30% | €100 | None (50 max uses) |

**Reviews (5)**: Anna and Bob have pre-seeded reviews on the Red Velvet Rose, Purple Orchid, Romance Bouquet, and Brass Watering Can.

---

## SOLID PRINCIPLES IMPLEMENTATION

### S — Single Responsibility
Each class has exactly one reason to change:
- `OrderBuilder` — only constructs `Order` objects
- `CartSessionService` — only manages session-backed cart state
- `LoggingProductRepository` — only adds logging to a repository
- `OrderStateMachine` — only validates and applies order status transitions
- `ProductFilterAdapter` — only converts query strings to filter objects

### O — Open/Closed
The system is open for extension, closed for modification:
- New sort order: implement `IProductSortStrategy`, register → zero existing code changed
- New post-order action: implement `IOrderEventHandler`, register → `OrderFacade` unchanged
- New validation rule: create an `OrderValidationHandler` subclass → existing chain handlers unchanged
- New admin panel feature: add a controller under `Controllers/Admin/` → no other controllers changed

### L — Liskov Substitution
- `LoggingProductRepository` is a fully substitutable `IProductRepository` — all consumers behave identically whether logging is active or not
- All `IProductSortStrategy` implementations are interchangeable — `ProductSortStrategyResolver` uses them uniformly
- All `IOrderEventHandler` implementations are interchangeable — `OrderFacade` fires them uniformly through the interface

### I — Interface Segregation
Interfaces are minimal and focused:
- `IProductRepository` — product data access only
- `IOrderRepository` — order data access only
- `IProductSortStrategy` — 3 members: `Key`, `Label`, `Sort()`
- `IOrderEventHandler` — 1 method: `HandleOrderPlacedAsync()`

No "fat" interfaces requiring stub implementations.

### D — Dependency Inversion
High-level modules depend on abstractions:
- `ProductService` depends on `IProductRepository` (never `ProductRepository` or `LoggingProductRepository`)
- `OrderService` depends on `IOrderRepository`, `IProductRepository`, `OrderFacade`, `OrderStateMachine`
- `OrderFacade` depends on `IEnumerable<IOrderEventHandler>` — never on concrete handler types
- `CatalogController` depends on `IProductService`, `IReviewService`, `IWishlistService` — never on service implementations

---

## SUMMARY TABLE OF DESIGN PATTERNS

| # | Pattern | Category | File(s) | Key Classes |
|---|---------|----------|---------|-------------|
| C1 | Factory | Creational | `Patterns/Creational/RepositoryFactory.cs` | `RepositoryFactory` |
| C2 | Builder | Creational | `Patterns/Creational/OrderBuilder.cs` | `OrderBuilder`, `OrderFacade` (director) |
| C3 | Singleton | Creational | `Patterns/Creational/CartSessionService.cs` | `CartSessionService` (scoped singleton), `CartLine` |
| C4 | Prototype | Creational | `Patterns/Creational/ProductTemplate.cs` | `ProductTemplate`, `ProductsController.Duplicate` |
| S1 | Repository | Structural | `Repositories/I*.cs` + `Repositories/*.cs` | All `I*Repository` interfaces + EF Core implementations |
| S2 | Facade | Structural | `Patterns/Structural/OrderFacade.cs` | `OrderFacade`, `OrderResult` |
| S3 | Decorator | Structural | `Patterns/Structural/LoggingProductRepository.cs` | `LoggingProductRepository` wraps `ProductRepository` |
| S4 | Adapter | Structural | `Patterns/Structural/ProductFilterAdapter.cs` | `ProductFilterAdapter`, `ProductFilter` |
| B1 | Strategy | Behavioral | `Patterns/Behavioral/IProductSortStrategy.cs` | `IProductSortStrategy`, `SortByName`, `SortByPriceAsc`, `SortByPriceDesc`, `SortByNewest`, `SortByRating`, `ProductSortStrategyResolver` |
| B2 | Observer | Behavioral | `Patterns/Behavioral/IOrderEventHandler.cs` | `IOrderEventHandler`, `StockReducerHandler`, `LowStockCheckerHandler` |
| B3 | State | Behavioral | `Patterns/Behavioral/OrderStateMachine.cs` | `OrderStateMachine` |
| B4 | Chain of Responsibility | Behavioral | `Patterns/Behavioral/OrderValidationChain.cs` | `OrderValidationHandler`, `UserValidationHandler`, `CartNotEmptyHandler`, `StockValidationHandler`, `ValidationContext` |

---

## KEY CODE EXCERPTS

### C2 Builder — Order construction from cart
```csharp
// OrderFacade.PlaceOrderAsync
var order = new OrderBuilder()
    .ForUser(userId)
    .WithItems(cartItems)
    .WithDiscount(discount)
    .Build();
// Build() computes: subtotal, discountAmount, totalPrice
```

### C3 Singleton — Session cart lazy load + cache
```csharp
// CartSessionService
private List<CartLine> Load()
{
    if (_lines is not null) return _lines;       // return cached
    var json = session?.GetString(SessionKey);
    _lines = JsonSerializer.Deserialize<List<CartLine>>(json) ?? new();
    return _lines;
}
```

### C4 Prototype — Product duplication
```csharp
// Admin/ProductsController.Duplicate
var template = new ProductTemplate(source);
var clone = template.Clone();    // Id=0, Stock=0, Name+=" (Copy)"
await products.CreateAsync(clone);
```

### S3 Decorator — Transparent logging wrapper
```csharp
// LoggingProductRepository
public async Task<List<Product>> GetAllAsync(ProductFilter? filter = null)
{
    _log.LogInformation("ProductRepository.GetAllAsync filter={@Filter}", filter);
    var result = await _inner.GetAllAsync(filter);
    _log.LogInformation("ProductRepository.GetAllAsync returned {Count} products", result.Count);
    return result;
}
```

### S4 Adapter — Query string → typed filter
```csharp
// CatalogController.Index
var filter = adapter.Adapt(Request.Query);  // converts ?color=Red&minPrice=10&sort=price_asc
var items  = await products.SearchAsync(filter);
```

### B1 Strategy — Runtime sort selection
```csharp
// ProductService.SearchAsync
var items  = await products.GetAllAsync(filter);
var sorter = sortResolver.Resolve(filter.Sort);  // picks correct strategy by key
return sorter.Sort(items).ToList();
```

### B2 Observer — Decouple post-order side effects
```csharp
// OrderFacade.PlaceOrderAsync (after order is persisted)
foreach (var h in eventHandlers)
    await h.HandleOrderPlacedAsync(order);
// eventHandlers = [StockReducerHandler, LowStockCheckerHandler]
```

### B3 State — Guard illegal transitions
```csharp
// OrderStateMachine
private static readonly Dictionary<OrderStatus, HashSet<OrderStatus>> Allowed = new()
{
    [OrderStatus.Pending]    = [OrderStatus.Processing, OrderStatus.Cancelled],
    [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
    [OrderStatus.Shipped]    = [OrderStatus.Delivered],
    [OrderStatus.Delivered]  = [],
    [OrderStatus.Cancelled]  = []
};

public void Transition(ref OrderStatus current, OrderStatus next)
{
    if (!CanTransition(current, next))
        throw new InvalidOperationException($"Cannot move order from {current} to {next}.");
    current = next;
}
```

### B4 Chain of Responsibility — Composable validation
```csharp
// OrderFacade.PlaceOrderAsync
var userHandler  = new UserValidationHandler(users);
var cartHandler  = new CartNotEmptyHandler();
var stockHandler = new StockValidationHandler(products);
userHandler.LinkWith(cartHandler).LinkWith(stockHandler);
await userHandler.HandleAsync(ctx);
if (!ctx.IsValid) return OrderResult.Failure(ctx.Errors);
```

---

## BIBLIOGRAPHY (SUGGESTED)

1. Gamma, E., Helm, R., Johnson, R., Vlissides, J. *Design Patterns: Elements of Reusable Object-Oriented Software*. Addison-Wesley, 1994. (Gang of Four)
2. Martin, R.C. *Clean Architecture: A Craftsman's Guide to Software Structure and Design*. Prentice Hall, 2017.
3. Martin, R.C. *Agile Software Development: Principles, Patterns, and Practices*. Prentice Hall, 2002. (SOLID Principles)
4. Microsoft. *ASP.NET Core Documentation*. https://learn.microsoft.com/en-us/aspnet/core/
5. Microsoft. *Entity Framework Core Documentation*. https://learn.microsoft.com/en-us/ef/core/
6. Npgsql. *Npgsql Entity Framework Core Provider for PostgreSQL*. https://www.npgsql.org/efcore/
7. BCrypt.Net. *BCrypt.Net-Next — Password hashing for .NET*. https://github.com/BcryptNet/bcrypt.net
8. Bootstrap. *Bootstrap 5 Documentation*. https://getbootstrap.com/docs/5.3/

---

*End of Documentation*

