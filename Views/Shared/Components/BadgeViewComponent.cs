using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class BadgeViewComponent : ViewComponent
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BadgeViewComponent(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync(string badgeType, int? restaurantId = null)
    {
        int count = 0;
        var userId = _userManager.GetUserId(HttpContext.User);

        if (badgeType == "Cart")
        {
            if (userId != null)
            {
                count = await _context.OrderItems
                    .Where(oi => oi.Order.UserId == userId && oi.Order.Status == "Pending")
                    .SumAsync(oi => oi.Quantity);
            }
            else
            {

                var orderId = HttpContext.Session.GetInt32("GuestOrderId");
                if (orderId.HasValue)
                {
                    count = await _context.OrderItems
                        .Where(oi => oi.OrderId == orderId && oi.Order.Status == "Pending")
                        .SumAsync(oi => oi.Quantity);
                }
            }
        }

        else if (badgeType == "Incoming" && restaurantId.HasValue)
        {

            count = await _context.Orders
                .CountAsync(o => o.RestaurantId == restaurantId && o.Status == "Placed");
        }

        return View(count);
    }
}