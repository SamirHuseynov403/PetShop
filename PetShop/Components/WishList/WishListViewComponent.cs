using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PetShop.Data.DataContext;
using PetShop.Data.Entities;
using PetShop.Models.ViewModels;
using PetShop.Models;
using WishListViewModel = PetShop.Models.ViewModels.WishListViewModel;

namespace PetShop.Components.WishList
{
    public class WishListViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public WishListViewComponent(AppDbContext context)
        {
            _context = context;
        }

        const string WISHLIST = "WishList";

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listWish = GetBasket();
            var listProducts = _context.Products.ToList();
            var list = new List<WishListProducts>();

            foreach (var product in listProducts)
            {
                foreach (var item in listWish)
                {
                    if (product.Id == item.ProductId)
                    {
                        list.Add(new WishListProducts
                        {
                            Name = product.Name,
                            Price = product.Price,
                            ProductId = item.ProductId
                        });
                    }
                }
            }

            var wishListViewModel = new WishListViewModel
            {
                WishListItems = GetBasket(),
                Wishes = list
            };

            return View(wishListViewModel);
        }
        public List<WishListCookieItemModel> GetBasket()
        {
            var wishListCookie = Request.Cookies[WISHLIST];
            var wishList = new List<WishListCookieItemModel>();
            if (!string.IsNullOrEmpty(wishListCookie))
            {
                wishList = JsonConvert.DeserializeObject<List<WishListCookieItemModel>>(wishListCookie) ?? [];
            }
            return wishList;
        }
    }
}
