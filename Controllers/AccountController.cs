using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using FoodDeliveryApi.Models;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly UserService _userService;

    public AccountController(UserManager<ApplicationUser> userManager, UserService userService)
    {
        _userManager = userManager;
        _userService = userService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(string firstName, string lastName, string email, string password, string role, string username, string phoneNumber, string address)
    {
        var user = new ApplicationUser
        {
            FirstName = firstName,
            LastName = lastName,
            UserName = username,
            Email = email,
            PhoneNumber = phoneNumber,
            Address = address
        };

        var result = await _userService.RegisterAsync(user, password, role);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        return Content(string.Join(" | ", result.Errors.Select(e => e.Description)));
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var result = await _userService.LoginAsync(username, password);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    public async Task<IActionResult> Logout()
    {
        await _userService.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Profile(string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            userId = _userManager.GetUserId(User);
        }

        var user = await _userService.GetProfileAsync(userId);

        if (user == null)
            return Content("User not found");

        return View(user);
    }
}