using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryApi.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please, enter name for dish")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Please,enter a price.")]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public string Category { get; set; } = null!;
        public string? ImageUrl { get; set; }
        // Foreign Key
        public int RestaurantId { get; set; } 
        public Restaurant? Restaurant { get; set; }
    }
}