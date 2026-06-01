using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.EntityFrameworkCore;

public class OrderItemService
{
    private readonly AppDbContext _context;

    public OrderItemService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItem?> GetMenuItemWithRestaurantAsync(int menuItemId)
    {
        return await _context.MenuItems
            .Include(m => m.Restaurant)
            .FirstOrDefaultAsync(m => m.Id == menuItemId);
    }

    public async Task AddOrIncrementAsync(int orderId, MenuItem menuItem)
    {
        var orderItem = await _context.OrderItems
            .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.MenuItemId == menuItem.Id);

        if (orderItem == null)
        {
            orderItem = new OrderItem
            {
                MenuItemId = menuItem.Id,
                OrderId = orderId,
                Quantity = 1,
                Price = menuItem.Price
            };
            _context.OrderItems.Add(orderItem);
        }
        else
        {
            orderItem.Quantity++;
        }

        await _context.SaveChangesAsync();
    }
}