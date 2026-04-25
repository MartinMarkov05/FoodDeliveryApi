using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace FoodDeliveryApi.Controllers
{

    public class RestaurantController : Controller
    {
        private readonly AppDbContext _context;
            private readonly UserManager<ApplicationUser> _userManager;

        public RestaurantController(AppDbContext context,UserManager<ApplicationUser> userManager)
        {
            _context = context;
                    _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var restaurants = await _context.Restaurants.Include(r => r.MenuItems).ToListAsync();
            return View(restaurants);
        }

        [HttpGet]
[Authorize(Roles = "Owner")]
public IActionResult Create()
{
    return View(); 
}

        [HttpGet]
         [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Edit(int id)
        {
            var restaurant  = await _context.Restaurants.FirstOrDefaultAsync(r => r.Id == id);

            if (restaurant == null)
            return NotFound();

            return View(restaurant);
        }
        

[HttpPost]
[Authorize(Roles = "Owner")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Restaurant restaurant)
{
    // 1. Намираме оригиналния ресторант в базата
    var restaurantInDb = await _context.Restaurants.FirstOrDefaultAsync(r => r.Id == id);

    if (restaurantInDb == null) return NotFound();

    // 2. Проверка за сигурност (OwnerId)
    var userId = _userManager.GetUserId(User);
    if (restaurantInDb.OwnerId != userId) return Forbid();

    // 3. Ръчно обновяваме само полетата, които искаме
    restaurantInDb.Name = restaurant.Name;
    restaurantInDb.Description = restaurant.Description;
    restaurantInDb.Address = restaurant.Address;
    restaurantInDb.WorkTime = restaurant.WorkTime;
    restaurantInDb.ImageUrl = restaurant.ImageUrl;

    // 4. Записваме промените (тук ModelState няма да ни спре за Owner или MenuItems)
    await _context.SaveChangesAsync();
    
    return RedirectToAction("Menu", "Menu",new { id = restaurantInDb.Id });
}

        [HttpPost]
         [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Create(Restaurant restaurant)
        {
            var ownerId = _userManager.GetUserId(User);
            restaurant.OwnerId = ownerId;

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
            _context.Restaurants.Add(restaurant);
            await _context.SaveChangesAsync();
            return View(restaurant);
        }

        [HttpGet]
        public async Task<IActionResult> IncomingOrders(int restaurantId)
        {
            var orders = await _context.Orders
            .Include(o=>o.OrderItems)
            .ThenInclude(oi=>oi.MenuItem)
            .Where(o=>o.RestaurantId == restaurantId && o.Status != "Pending")
            .OrderByDescending(o=>o.CreatedAt)
            .ToListAsync();

            if(orders == null)
                return View(null);
            

            return View(orders);
        }

       [HttpPost]
public async Task<IActionResult> UpdateStatus(int orderId, string newStatus)
{
    var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
    if (order == null) return NotFound();

    order.Status = newStatus;
    await _context.SaveChangesAsync();

    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || true) 
    {
        return Ok(); 
    }

    return RedirectToAction("IncomingOrders", new { restaurantId = order.RestaurantId });
}
    }
}