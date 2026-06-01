namespace FoodDeliveryApi.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Address { get; set; } = null!;

        public string ImageUrl { get; set; } = null!;
        public string WorkTime { get; set; } = null!;

        public string OwnerId { get; set; }  = null!;
        public ApplicationUser Owner { get; set; }  = null!;
        public List<MenuItem> MenuItems { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }
} 