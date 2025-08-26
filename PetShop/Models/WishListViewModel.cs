namespace PetShop.Models
{
    public class WishListViewModel
    {
        public int CountWishList { get; set; }
        public List<WishListItemViewModel> WishListItems { get; set; } = new List<WishListItemViewModel>();
    }
}
