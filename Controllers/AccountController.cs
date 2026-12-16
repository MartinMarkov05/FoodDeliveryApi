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
    public async Task<IActionResult> Register(string firstName, string lastName, string email, string password, string role, string phoneNumber, string address)
    {
        var user = new ApplicationUser
        {
            FirstName = firstName,
            LastName = lastName,
            UserName = email,
            Email = email,
            PhoneNumber = phoneNumber,
            Address = address
        };

        var result = await _userService.RegisterAsync(user, password, role);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
{
    ModelState.AddModelError(
        string.Empty,
        error.Description
    );
}

return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(
    string username,
    string password)
{
    if (string.IsNullOrWhiteSpace(username) ||
        string.IsNullOrWhiteSpace(password))
    {
        ModelState.AddModelError(
            "",
            "Please enter your email and password."
        );

        return View();
    }

    var result = await _userService.LoginAsync(
        username.Trim(),
        password
    );

    if (result.Succeeded)
    {
        return RedirectToAction("Index", "Home");
    }

    ModelState.AddModelError(
        "",
        "Invalid email or password."
    );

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