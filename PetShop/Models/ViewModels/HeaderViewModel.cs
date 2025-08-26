using static PetShop.Controllers.BasketController;

namespace PetShop.Models.ViewModels
{
    public class HeaderViewModel
    {
        public List<BasketItemViewModel> BasketItems { get; set; } = new List<BasketItemViewModel>();
        public List<WishListItemViewModel> WishLists { get; set; } = new List<WishListItemViewModel>();
        public WishListViewModel? WishListViewModel { get; set; }
        public int countBasket { get; set; } = 0;
        public int countWishList { get; set; } = 0;
    }
}
