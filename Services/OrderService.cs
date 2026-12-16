using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.EntityFrameworkCore;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetIncomingOrdersAsync(int restaurantId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .Where(o => o.RestaurantId == restaurantId && o.Status != "Pending")
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> GetPendingOrderAsync(string userId, int restaurantId)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(o => o.UserId == userId &&
                                      o.RestaurantId == restaurantId &&
                                      o.Status == "Pending");
    }

    public async Task<Order?> GetGuestOrderAsync(int guestOrderId)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == guestOrderId && o.Status == "Pending");
    }

    public async Task<Order?> GetCartAsync(string userId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == "Pending");
    }

    public async Task<Order?> GetCartByIdAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.Status == "Pending");
    }

    public async Task<Order> CreateOrderAsync(string? userId, int restaurantId)
    {
        var order = new Order
        {
            UserId = userId,
            RestaurantId = restaurantId,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending",
            FirstName = "",
            LastName = "",
            Address = "",
            Phone = ""
        };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task UpdateQuantityAsync(int orderItemId, int qty)
    {
        var item = await _context.OrderItems.FindAsync(orderItemId);
        if (item == null) return;
        item.Quantity = qty;
        await _context.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(int orderItemId)
    {
        var item = await _context.OrderItems.FindAsync(orderItemId);
        if (item == null) return;
        _context.OrderItems.Remove(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int orderId, string newStatus)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null) return;
        order.Status = newStatus;
        await _context.SaveChangesAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }

    public async Task<bool> SendOrderAsync(int orderId, string firstName, string lastName, string phone, string address, double? latitude = null, double? longitude = null)
{
    var order = await GetOrderByIdAsync(orderId);

    if (order == null || !order.OrderItems.Any())
        return false;

    order.FirstName = firstName;
    order.LastName = lastName;
    order.Phone = phone;
    order.Address = address;
    order.Latitude = latitude;
    order.Longitude = longitude;
    order.Status = "Placed";
    order.CreatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
    return true;
}
}