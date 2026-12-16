using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace FoodDeliveryApi.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly OrderService _orderService;
        private readonly RestaurantService _restaurantService;

        public RestaurantController(
            UserManager<ApplicationUser> userManager,
            OrderService orderService,
            RestaurantService restaurantService)
        {
            _userManager = userManager;
            _orderService = orderService;
            _restaurantService = restaurantService;
        }

        [HttpGet]
        [Authorize(Roles = "Owner")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Restaurant restaurant)
        {
            var ownerId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }

            restaurant.OwnerId = ownerId;

            await _restaurantService.CreateAsync(restaurant);

            TempData["RestaurantCreated"] = true;

            return RedirectToAction(nameof(Create));
        }

        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Edit(int id)
        {
            var restaurant = await _restaurantService.GetByIdAsync(id);

            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }

        [HttpPost]
[Authorize(Roles = "Owner")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Restaurant restaurant)
{
    var restaurantInDb = await _restaurantService.GetByIdAsync(id);

    if (restaurantInDb == null)
        return NotFound();

    var userId = _userManager.GetUserId(User);

    if (restaurantInDb.OwnerId != userId)
        return Forbid();

    await _restaurantService.UpdateAsync(id, restaurant);

    TempData["RestaurantUpdated"] = true;

    return RedirectToAction(nameof(Edit), new { id });
}

        [HttpGet]
        public async Task<IActionResult> IncomingOrders(int restaurantId)
        {
            var orders = await _orderService.GetIncomingOrdersAsync(restaurantId);

            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, string newStatus)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);

            if (order == null)
                return NotFound();

            await _orderService.UpdateStatusAsync(orderId, newStatus);

            return Ok();
        }
    }
}