using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;
using server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<EshopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/products", async (EshopDbContext db) => await db.Products.AsNoTracking().ToListAsync());

app.MapGet("/api/products/{id:int}", async (int id, EshopDbContext db) =>
    await db.Products.FindAsync(id) is Product product ? Results.Ok(product) : Results.NotFound());

app.MapGet("/api/cart/new", () => Results.Ok(new { cartKey = Guid.NewGuid().ToString("N") }));

app.MapGet("/api/cart/{cartKey}", async (string cartKey, EshopDbContext db) =>
{
    var cart = await db.Carts
        .Include(c => c.Items)
        .ThenInclude(i => i.Product)
        .FirstOrDefaultAsync(c => c.CartKey == cartKey);

    if (cart is null)
    {
        return Results.NotFound(new { message = "Cart not found." });
    }

    var items = cart.Items.Select(item => new CartItemDto(
        item.ProductId,
        item.Product.Name,
        item.Quantity,
        item.UnitPrice,
        item.Product.ImageUrl)).ToList();

    return Results.Ok(new CartDto(cart.CartKey, items, items.Sum(i => i.Quantity), items.Sum(i => i.Quantity * i.UnitPrice)));
});

app.MapPost("/api/cart/{cartKey}/items", async (string cartKey, CartItemRequest request, EshopDbContext db) =>
{
    if (request == null || request.ProductId < 1 || request.Quantity < 1)
    {
        return Results.BadRequest(new { message = "Invalid cart item request." });
    }

    var product = await db.Products.FindAsync(request.ProductId);
    if (product is null)
    {
        return Results.NotFound(new { message = "Product not found." });
    }

    var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.CartKey == cartKey);
    if (cart is null)
    {
        cart = new Cart
        {
            CartKey = cartKey,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        db.Carts.Add(cart);
    }

    var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
    if (existingItem is null)
    {
        cart.Items.Add(new CartItem
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
        });
    }
    else
    {
        existingItem.Quantity = request.Quantity;
        existingItem.UnitPrice = product.Price;
    }

    cart.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    return Results.Ok(new { cartKey = cart.CartKey, message = "Cart updated." });
});

app.MapDelete("/api/cart/{cartKey}/items/{productId:int}", async (string cartKey, int productId, EshopDbContext db) =>
{
    var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.CartKey == cartKey);
    if (cart is null)
    {
        return Results.NotFound(new { message = "Cart not found." });
    }

    var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
    if (item is null)
    {
        return Results.NotFound(new { message = "Cart item not found." });
    }

    db.CartItems.Remove(item);
    cart.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapPost("/api/cart/{cartKey}/clear", async (string cartKey, EshopDbContext db) =>
{
    var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.CartKey == cartKey);
    if (cart is null)
    {
        return Results.NotFound(new { message = "Cart not found." });
    }

    db.CartItems.RemoveRange(cart.Items);
    cart.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Cart cleared." });
});

app.MapGet("/api/orders/{orderNumber}", async (string orderNumber, EshopDbContext db) =>
{
    var order = await db.Orders
        .Include(o => o.Items)
        .ThenInclude(i => i.Product)
        .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

    return order is not null ? Results.Ok(order) : Results.NotFound();
});

app.MapPost("/api/orders", async (OrderRequest orderRequest, EshopDbContext db, IEmailSender emailSender) =>
{
    if (orderRequest == null || string.IsNullOrWhiteSpace(orderRequest.CustomerName) || string.IsNullOrWhiteSpace(orderRequest.Email) || string.IsNullOrWhiteSpace(orderRequest.ShippingAddress))
    {
        return Results.BadRequest(new { message = "Invalid order request." });
    }

    var lineItems = new List<OrderItem>();
    Cart? cart = null;

    if (!string.IsNullOrWhiteSpace(orderRequest.CartKey))
    {
        cart = await db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.CartKey == orderRequest.CartKey);
        if (cart != null)
        {
            lineItems.AddRange(cart.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Product = item.Product,
            }));
        }
    }

    if (!lineItems.Any())
    {
        if (orderRequest.Items == null || !orderRequest.Items.Any())
        {
            return Results.BadRequest(new { message = "Order must contain at least one item." });
        }

        var productIds = orderRequest.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();

        if (products.Count != productIds.Count)
        {
            return Results.BadRequest(new { message = "One or more products are invalid." });
        }

        foreach (var item in orderRequest.Items)
        {
            var product = products.First(p => p.Id == item.ProductId);
            lineItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                Product = product,
            });
        }
    }

    var order = new Order
    {
        OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}",
        CustomerName = orderRequest.CustomerName,
        Email = orderRequest.Email,
        Phone = orderRequest.Phone ?? string.Empty,
        ShippingAddress = orderRequest.ShippingAddress,
        Status = "Confirmed",
        TotalAmount = lineItems.Sum(item => item.UnitPrice * item.Quantity),
        CreatedAt = DateTime.UtcNow,
        Items = lineItems,
    };

    await db.Orders.AddAsync(order);
    if (cart is not null)
    {
        db.CartItems.RemoveRange(cart.Items);
        cart.UpdatedAt = DateTime.UtcNow;
    }

    await db.SaveChangesAsync();
    await emailSender.SendOrderConfirmationAsync(order);

    return Results.Created($"/api/orders/{order.OrderNumber}", new { order.OrderNumber, order.Status, order.TotalAmount });
});

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<EshopDbContext>();
dbContext.Database.EnsureCreated();
EshopDbSeed.Initialize(dbContext);

app.Run();

record CartItemRequest(int ProductId, int Quantity);
record CartItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, string ImageUrl);
record CartDto(string CartKey, List<CartItemDto> Items, int ItemCount, decimal TotalAmount);
record OrderRequest(string CustomerName, string Email, string ShippingAddress, List<OrderItemRequest> Items, string? Phone = null, string? CartKey = null);
record OrderItemRequest(int ProductId, int Quantity);
