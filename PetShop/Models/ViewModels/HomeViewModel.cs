using PetShop.Data.Entities;

namespace PetShop.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Slider> Sliders { get; set; } = new List<Slider>();
        public List<Category> Categories { get; set; }= new List<Category>();
        public List<Product> Products { get; set; }=new List<Product>();
        public List<Product> bestSellingProducts { get; set; } = new List<Product>();
        public int CountProducts { get; set; } = 0;
    }
}
