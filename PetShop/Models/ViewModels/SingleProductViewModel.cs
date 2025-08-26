using PetShop.Data.Entities;

namespace PetShop.Models.ViewModels
{
    public class SingleProductViewModel
    {
        public Product Product { get; set; }=null!;
        public List<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    }
}
