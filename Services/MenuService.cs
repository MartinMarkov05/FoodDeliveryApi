using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.EntityFrameworkCore;

public class MenuService
{
    private readonly AppDbContext _context;

    public MenuService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Restaurant?> GetRestaurantAsync(
        int restaurantId)
    {
        return await _context.Restaurants
            .FirstOrDefaultAsync(r => r.Id == restaurantId);
    }

    public async Task<Restaurant?> GetRestaurantWithMenuAsync(
        int restaurantId)
    {
        return await _context.Restaurants
            .Include(r => r.MenuItems)
            .Include(r => r.Orders)
            .FirstOrDefaultAsync(r => r.Id == restaurantId);
    }

    public async Task<MenuItem?> GetByIdAsync(int id)
    {
        return await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task AddAsync(MenuItem menuItem)
    {
        _context.MenuItems.Add(menuItem);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MenuItem menuItem)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var menuItem = await _context.MenuItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (menuItem == null)
            return;

        _context.MenuItems.Remove(menuItem);

        await _context.SaveChangesAsync();
    }
}