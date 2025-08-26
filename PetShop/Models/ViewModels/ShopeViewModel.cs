using PetShop.Data.Entities;

namespace PetShop.Models.ViewModels
{
    public class ShopeViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public int CountProducts { get; set; } = 0;
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}
