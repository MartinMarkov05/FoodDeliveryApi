using Microsoft.EntityFrameworkCore;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace FoodDeliveryApi.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(AppDbContext context,UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


       [HttpPost]
public async Task<IActionResult> Create(int menuItemId)
{
    // 1. Вземаме продукта от базата (за да сме сигурни за цената)
    var menuItem = await _context.MenuItems
        .Include(m => m.Restaurant)
        .FirstOrDefaultAsync(m => m.Id == menuItemId);

    if (menuItem == null) return NotFound();

    Order? order = null;
    // 2. Вземаме текущия потребител (UserId)
    var userId = _userManager.GetUserId(User);
    if(userId != null)
            {
                  order = await _context.Orders
        .FirstOrDefaultAsync(o => o.UserId == userId && 
                                 o.RestaurantId == menuItem.RestaurantId && 
                                 o.Status == "Pending");
            }
            else
            {
                int? guestOrderId = HttpContext.Session.GetInt32("GuestOrderId");
                if (guestOrderId.HasValue)
                {
                    order = await _context.Orders
                    .FirstOrDefaultAsync(o=>o.Id == guestOrderId.Value && o.Status == "Pending");
                }
            }
    // 3. Проверяваме дали вече има "отворена" поръчка за този ресторант
   

    if (order == null)
    {
        // СЪЗДАВАМЕ НОВА ПОРЪЧКА
        order = new Order
        {
            UserId = userId,
            RestaurantId = menuItem.RestaurantId,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending",
            FirstName = "", 
            LastName = "",
            Address = "",
            Phone = ""
        };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(); // Тук базата генерира Id-то на поръчката!
        if (userId == null)
        {
            HttpContext.Session.SetInt32("GuestOrderId", order.Id);
        }
    }

    // 4. Сега вече имаме existingOrder.Id (независимо дали е стара или току-що създадена)


    var orderItem = await _context.OrderItems
        .FirstOrDefaultAsync(oi => oi.OrderId == order.Id && oi.MenuItemId == menuItemId);
       if(orderItem == null)
            {
                 orderItem = new OrderItem
    {
        MenuItemId = menuItem.Id,
        OrderId = order.Id, // Вече имаме Id!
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

    return RedirectToAction("Menu","Menu",new { id = menuItem.RestaurantId }); // Примерно
}
[HttpGet]
public async Task<IActionResult> Cart()
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    Order? order = null;

    if (userId != null)
    {
        // 1. Логика за логнат потребител
        order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == "Pending");

        if (order != null)
        {
            // Вземаме данните от профила само ако поръчката още няма такива
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                order.FirstName ??= user.FirstName;
                order.LastName ??= user.LastName;
                order.Phone ??= user.PhoneNumber;
                order.Address ??= user.Address;
            }
        }
    }
    else
    {
        // 2. Логика за ГОСТ
        int? guestOrderId = HttpContext.Session.GetInt32("GuestOrderId");
        if (guestOrderId.HasValue)
        {
            order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == guestOrderId.Value && o.Status == "Pending");
        }
    }

    // Връщаме View-то. Ако order е null, View-то ще покаже "Empty Cart"
    return View(order);
}
    

    [HttpPost]
public async Task<IActionResult> RemoveItem(int id)
{
    var item = await _context.OrderItems.FindAsync(id);
    if (item == null) return NotFound();

    _context.OrderItems.Remove(item);
    await _context.SaveChangesAsync();
    return Ok();
}

[HttpPost]
public async Task<IActionResult> UpdateQuantity(int id, int qty)
{
    var item = await _context.OrderItems.FindAsync(id);
    if (item == null) return NotFound();

    item.Quantity = qty;
    await _context.SaveChangesAsync();
    return Ok();
}


public async Task<IActionResult> SendOrder(int orderId, string FirstName, string LastName, string Phone, string Address)
{
   var order = await _context.Orders.Include(o=>o.OrderItems)
   .FirstOrDefaultAsync(o=> o.Id == orderId);

   if (order == null || !order.OrderItems.Any()) 
    {
        return RedirectToAction("Cart"); // Защита срещу празна поръчка
    }

    order.FirstName = FirstName;
    order.LastName = LastName;
    order.Phone = Phone;
    order.Address = Address;
    
    // 3. Сменяме статуса, за да се появи в таблото на ресторанта
    order.Status = "Placed"; 
    order.CreatedAt = DateTime.UtcNow;

    // Ако поръчката е на гост (няма UserId), чистим ключа от сесията
if (string.IsNullOrEmpty(order.UserId))
{
    HttpContext.Session.Remove("GuestOrderId");
}
    await _context.SaveChangesAsync();
    return RedirectToAction("Success", new { id = order.Id });
}
[HttpGet]
public async Task<IActionResult> Success(int id)
{
    var order = await _context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
        .FirstOrDefaultAsync(o => o.Id == id);

    if (order == null) return NotFound();

    // Проверка: ако е логнат потребител, дали това е неговото ID?
    var userId = _userManager.GetUserId(User);
    if (order.UserId != null && order.UserId != userId)
    {
        return Forbid(); // Не е твоята поръчка!
    }
    
    // За гости е по-трудно, но поне можем да проверим дали статусът е "Placed"
    if (order.Status == "Pending") return RedirectToAction("Cart");

    return View(order);
}
}
}
