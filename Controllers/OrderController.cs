using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryApi.Controllers
{
    public class OrderController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly OrderService _orderService;

        private readonly OrderItemService _orderItemService;

        public OrderController(UserManager<ApplicationUser> userManager, OrderService orderService, OrderItemService orderItemService)
        {
            _userManager = userManager;
            _orderService = orderService;
            _orderItemService = orderItemService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int menuItemId)
        {
            var menuItem = await _orderItemService.GetMenuItemWithRestaurantAsync(menuItemId);
            if (menuItem == null) return NotFound();

            var order = await GetOrCreateOrderAsync(menuItem);

            await _orderItemService.AddOrIncrementAsync(order.Id, menuItem);

            return RedirectToAction("Menu", "Menu", new { id = menuItem.RestaurantId });
        }

        private async Task<Order> GetOrCreateOrderAsync(MenuItem menuItem)
        {
            var userId = _userManager.GetUserId(User);
            Order? order = null;

            if (userId != null)
            {
                order = await _orderService.GetPendingOrderAsync(userId, menuItem.RestaurantId);
            }
            else
            {
                int? guestOrderId = HttpContext.Session.GetInt32("GuestOrderId");
                if (guestOrderId.HasValue)
                {
                    order = await _orderService.GetGuestOrderAsync(guestOrderId.Value);
                }
            }

            if (order == null)
            {
                order = await _orderService.CreateOrderAsync(userId, menuItem.RestaurantId);
                if (userId == null)
                {
                    HttpContext.Session.SetInt32("GuestOrderId", order.Id);
                }
            }

            return order;
        }

        [HttpGet]
        public async Task<IActionResult> Cart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Order? order = null;

            if (userId != null)
            {
                order = await _orderService.GetCartAsync(userId);
                if (order != null)
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        order.FirstName = user.FirstName;
                        order.LastName = user.LastName;
                        order.Phone = user.PhoneNumber;
                        order.Address = user.Address;
                    }
                }
            }
            else
            {
                int? guestOrderId = HttpContext.Session.GetInt32("GuestOrderId");
                if (guestOrderId.HasValue)
                {
                    order = await _orderService.GetCartByIdAsync(guestOrderId.Value);
                }
            }

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int qty)
        {
            await _orderService.UpdateQuantityAsync(id, qty);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int id)
        {
            await _orderService.RemoveItemAsync(id);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> SendOrder(int orderId, string FirstName, string LastName, string Phone, string Address)
        {
            var success = await _orderService.SendOrderAsync(orderId, FirstName, LastName, Phone, Address);

            if (!success)
                return RedirectToAction("Cart");

            HttpContext.Session.Remove("GuestOrderId");

            return RedirectToAction("Success", new { id = orderId });
        }

        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (order.UserId != null && order.UserId != userId)
            {
                return Forbid();
            }

            if (order.Status == "Pending") return RedirectToAction("Cart");

            return View(order);
        }
    }
}