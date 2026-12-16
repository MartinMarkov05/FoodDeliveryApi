using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FoodDeliveryApi.Controllers
{
    public class HomeController : Controller
    {
        private readonly RestaurantService _restaurantService;

        public HomeController(RestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var restaurants = await _restaurantService.GetAllAsync();
            return View(restaurants);
        }

        [HttpGet]
public IActionResult About()
{
    return View();
}

[HttpGet]
public IActionResult Contact()
{
    return View();
}

[HttpGet]
[Authorize]
public IActionResult Favourites()
{
    return View();
}
    }
}