using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.EntityFrameworkCore;

public class RestaurantService
{
    private readonly AppDbContext _context;

    public RestaurantService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Restaurant>> GetAllAsync()
    {
        return await _context.Restaurants.ToListAsync();
    }

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        return await _context.Restaurants.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Restaurant> CreateAsync(Restaurant restaurant)
    {
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();
        return restaurant;
    }

    public async Task UpdateAsync(int id, Restaurant updated)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.Id == id);
        if (restaurant == null) return;

        restaurant.Name = updated.Name;
        restaurant.Description = updated.Description;
        restaurant.Address = updated.Address;
        restaurant.WorkTime = updated.WorkTime;
        restaurant.ImageUrl = updated.ImageUrl;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.Id == id);
        if (restaurant == null) return;

        _context.Restaurants.Remove(restaurant);
        await _context.SaveChangesAsync();
    }
}