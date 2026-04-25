using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Data;
using Microsoft.EntityFrameworkCore;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    private readonly AppDbContext _context;

   public AccountController(UserManager<ApplicationUser> userManager,
                             SignInManager<ApplicationUser> signInManager,
                             AppDbContext context) // Инжектирай го тук
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context; // Присвои го
    }

    // GET Register
    public IActionResult Register()
    {
        return View();
    }


    // POST Register
 
    [HttpGet]
    public async Task<IActionResult> Profile(string userId = null)
    {
       
        if (string.IsNullOrEmpty(userId))
    {
        userId = _userManager.GetUserId(User);
    }
       var user = await _context.Users
        .Include(u => u.Restaurants)
        .Include(u => u.Orders)
            .ThenInclude(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
        .FirstOrDefaultAsync(u => u.Id == userId);


        if(user == null)
        return Content("User not found");

        return View(user);
    }

   [HttpPost]
    public async Task<IActionResult> Register(string firstName, string lastName,string email, string password, string role,string username, string phoneNumber, string address)
    {
        var user = new ApplicationUser
        {
            FirstName = firstName,
            LastName = lastName,
            UserName = firstName,
            Email = email,
            PhoneNumber = phoneNumber,
            Address = address
        };

        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, role);
            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("Index", "Home");
        }

        return Content(string.Join(" | ", result.Errors.Select(e => e.Description)));
    }


    public IActionResult Login()
{
    return View();
}

[HttpPost]
public async Task<IActionResult> Login(string email, string password)
{
    var result = await _signInManager.PasswordSignInAsync(email, password, false, false);

    if (result.Succeeded)
    {
        return RedirectToAction("Index", "Home");
    }

    return View();
}

public async Task<IActionResult> Logout()
{
    await _signInManager.SignOutAsync();
    return RedirectToAction("Index", "Home");
}
}