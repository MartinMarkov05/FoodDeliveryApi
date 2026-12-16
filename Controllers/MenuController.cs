using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuService _menuService;
        private readonly ImageStorageService _imageStorageService;

        public MenuController(
            MenuService menuService,
            ImageStorageService imageStorageService)
        {
            _menuService = menuService;
            _imageStorageService = imageStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> Menu(int id)
        {
            var restaurant =
                await _menuService.GetRestaurantWithMenuAsync(id);

            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }

        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Add(int restaurantId)
        {
            var restaurant =
                await _menuService.GetRestaurantAsync(restaurantId);

            if (restaurant == null)
                return NotFound();

            if (restaurant.OwnerId != GetCurrentUserId())
                return Forbid();

            var model = new MenuItem
            {
                RestaurantId = restaurantId
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            [Bind("Name,Price,Description,Category,RestaurantId")]
            MenuItem menuItem,
            IFormFile? imageFile)
        {
            var restaurant =
                await _menuService.GetRestaurantAsync(
                    menuItem.RestaurantId);

            if (restaurant == null)
                return NotFound();

            if (restaurant.OwnerId != GetCurrentUserId())
                return Forbid();

            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError(
                    "ImageUrl",
                    "Please select a dish image.");
            }

            if (menuItem.Price <= 0)
            {
                ModelState.AddModelError(
                    "Price",
                    "Price must be greater than zero.");
            }

            if (!ModelState.IsValid)
                return View(menuItem);

            try
            {
                menuItem.ImageUrl =
                    await _imageStorageService
                        .SaveDishImageAsync(imageFile!);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("ImageUrl", ex.Message);

                return View(menuItem);
            }

            await _menuService.AddAsync(menuItem);

            return RedirectToAction(
                "Menu",
                "Menu",
                new { id = menuItem.RestaurantId });
        }

        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _menuService.GetByIdAsync(id);

            if (menuItem == null)
                return NotFound();

            var restaurant =
                await _menuService.GetRestaurantAsync(
                    menuItem.RestaurantId);

            if (restaurant == null)
                return NotFound();

            if (restaurant.OwnerId != GetCurrentUserId())
                return Forbid();

            return View(menuItem);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Name,Price,Description,Category")] MenuItem item,
            IFormFile? imageFile)
        {
            var existingItem =
                await _menuService.GetByIdAsync(id);

            if (existingItem == null)
                return NotFound();

            var restaurant =
                await _menuService.GetRestaurantAsync(
                    existingItem.RestaurantId);

            if (restaurant == null)
                return NotFound();

            if (restaurant.OwnerId != GetCurrentUserId())
                return Forbid();

            item.Id = existingItem.Id;
            item.RestaurantId = existingItem.RestaurantId;
            item.ImageUrl = existingItem.ImageUrl;

            if (item.Price <= 0)
            {
                ModelState.AddModelError(
                    "Price",
                    "Price must be greater than zero.");
            }

            if (!ModelState.IsValid)
                return View(item);

            // Replace the image only if a new file was selected.

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    item.ImageUrl =
                        await _imageStorageService
                            .SaveDishImageAsync(imageFile);
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("ImageUrl", ex.Message);

                    return View(item);
                }
            }

            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
            existingItem.Category = item.Category;
            existingItem.Price = item.Price;
            existingItem.ImageUrl = item.ImageUrl;

            await _menuService.UpdateAsync(existingItem);

            return RedirectToAction(
                "Menu",
                "Menu",
                new { id = existingItem.RestaurantId });
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _menuService.GetByIdAsync(id);

            if (menuItem == null)
                return NotFound();

            var restaurant =
                await _menuService.GetRestaurantAsync(
                    menuItem.RestaurantId);

            if (restaurant == null)
                return NotFound();

            if (restaurant.OwnerId != GetCurrentUserId())
                return Forbid();

            int restaurantId = menuItem.RestaurantId;

            await _menuService.DeleteAsync(id);

            return RedirectToAction(
                "Menu",
                "Menu",
                new { id = restaurantId });
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(
                ClaimTypes.NameIdentifier);
        }
    }
}