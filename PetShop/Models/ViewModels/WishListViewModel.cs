using PetShop.Data.Entities;

namespace PetShop.Models.ViewModels
{
    public class WishListViewModel
    {
        public List<WishListCookieItemModel> WishListItems { get; set; } = new List<WishListCookieItemModel>();
        public List<WishListProducts> Wishes { get; set; } = new List<WishListProducts>();
    }
}
