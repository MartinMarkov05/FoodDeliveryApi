using Microsoft.AspNetCore.Identity;

namespace FoodDeliveryApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }

        public string? LastName{get;set;}
        public string? Address { get; set; }

        // Navigation
        public List<Order> Orders { get; set; } = new();

        public List<Restaurant> Restaurants { get; set; } = new();
    }
}