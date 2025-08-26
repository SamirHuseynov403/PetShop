using PetShop.Data.Entities;

namespace PetShop.Models.ViewModels
{
    public class PartialViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
