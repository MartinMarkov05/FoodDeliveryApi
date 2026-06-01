using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<IActionResult> Menu(int id)
        {
            var restaurant = await _menuService.GetRestaurantWithMenuAsync(id);
            if (restaurant == null) return NotFound();

            return View(restaurant);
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
            if (ModelState.IsValid)
            {
                await _menuService.AddAsync(menuItem);
                return RedirectToAction("Menu", "Menu", new { id = menuItem.RestaurantId });
            }
            return View(menuItem);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _menuService.GetByIdAsync(id);
            if (menuItem == null) return NotFound();

            return View(menuItem);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, MenuItem item)
        {
            if (ModelState.IsValid)
            {
                await _menuService.UpdateAsync(item);
                return RedirectToAction("Menu", "Menu", new { id = item.RestaurantId });
            }
            return View(item);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _menuService.GetByIdAsync(id);
            if (menuItem == null) return NotFound();

            int restaurantId = menuItem.RestaurantId;
            await _menuService.DeleteAsync(id);
            return RedirectToAction("Menu", "Menu", new { id = restaurantId });
        }
    }
}