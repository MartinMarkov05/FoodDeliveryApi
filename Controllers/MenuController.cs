using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Data;
using Microsoft.EntityFrameworkCore;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
          public async Task<IActionResult> Add(int restaurantId)
        {
            var model = new MenuItem { RestaurantId = restaurantId };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Add(MenuItem menuItem)
        {
            // Проверяваме дали данните са валидни според атрибутите в модела
            if (ModelState.IsValid)
            {
                _context.MenuItems.Add(menuItem);
                await _context.SaveChangesAsync();
                return RedirectToAction("Menu", "Menu", new { id = menuItem.RestaurantId });
            }

            // Ако има грешка, връщаме същата форма със съответните съобщения
            return View(menuItem);
        }

        public async Task<IActionResult> Menu(int id)
        {
            var restaurant = await _context.Restaurants
            .Include(r => r.MenuItems)
            .Include(r=>r.Orders)
            .FirstOrDefaultAsync(r=>r.Id == id);

            if (restaurant == null)
            return NotFound();
            
            return View(restaurant);
        }

           [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem  = await _context.MenuItems.FirstOrDefaultAsync(m => m.Id == id);

            if (menuItem == null)
            return NotFound();

            return View(menuItem);
        }
[HttpPost]
         public async Task<IActionResult> Edit(int id, MenuItem item)
        {

            if (ModelState.IsValid)
            {
                 _context.Update(item);
                 await _context.SaveChangesAsync();
                 return RedirectToAction("Menu", "Menu",new { id = item.RestaurantId });
            }  
           
           return View(item);
        }

         public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _context.MenuItems.FirstOrDefaultAsync(m=>m.Id == id);
            if(menuItem == null)
            {
                return NotFound();
            }

            int restaurantId = menuItem.RestaurantId;

            _context.MenuItems.Remove(menuItem);
             await _context.SaveChangesAsync();
            return RedirectToAction("Menu", "Menu",new { id = restaurantId });
            }  
           
        }
    }
