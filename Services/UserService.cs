using FoodDeliveryApi.Data;
using FoodDeliveryApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public UserService(AppDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IdentityResult> RegisterAsync(ApplicationUser user, string password, string role)
    {
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, role);
            await _signInManager.SignInAsync(user, false);
        }

        return result;
    }

    public async Task<SignInResult> LoginAsync(
    string username,
    string password)
{
    var user = await _userManager.FindByEmailAsync(
        username.Trim()
    );

    if (user == null)
    {
        return SignInResult.Failed;
    }

    return await _signInManager.PasswordSignInAsync(
        user,
        password,
        isPersistent: false,
        lockoutOnFailure: true
    );
}

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<ApplicationUser?> GetProfileAsync(string userId)
    {
        return await _context.Users
            .Include(u => u.Restaurants)
            .Include(u => u.Orders)
                .ThenInclude(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }
}