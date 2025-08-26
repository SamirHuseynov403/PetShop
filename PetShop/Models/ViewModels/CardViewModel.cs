using static PetShop.Controllers.BasketController;

namespace PetShop.Models.ViewModels
{
    public class CardViewModel
    {
        public List<BasketCookieItemModel> BasketItems { get; set; } = new List<BasketCookieItemModel>();
        public List<CardProducts> CardProducts { get; set; }= new List<CardProducts>();
        public int ProductCount { get; set; }
    }
}
