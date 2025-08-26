using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PetShop.Controllers;
using PetShop.Data.DataContext;
using PetShop.Models;
using PetShop.Models.ViewModels;
using static PetShop.Controllers.BasketController;
using WishListViewModel = PetShop.Models.WishListViewModel;

namespace PetShop.Components.Header
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        const string BASKETKEY = "Basket";
        const string WISHLIST = "WishList";
        public HeaderViewComponent(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bios = await _context.Bios.FirstOrDefaultAsync();
            var socials = await _context.Socials.ToListAsync();
            ViewBag.Bio = bios;
            ViewBag.Socials = socials;
            var listBasket = GetBasketItems();
            var listWish = GetWishListItems();
            var wishListViewModel = GetWishListViewModel(listWish);
            var headerViewModel = new HeaderViewModel
            {
                BasketItems = GetBasketItems(),
                countBasket = listBasket.Sum(c => c.count),
                countWishList = listWish.Count
            };
            return View(headerViewModel);
        }
        public List<BasketItemViewModel> GetBasketItems()
        {
            var basketItemsInString = Request.Cookies[BASKETKEY];
            var basketItems = new List<BasketItemViewModel>();
            if (!string.IsNullOrEmpty(basketItemsInString))
            {
                basketItems = JsonConvert.DeserializeObject<List<BasketItemViewModel>>(basketItemsInString) ?? [];
            }
            return basketItems;
        }

        public List<WishListCookieItemModel> GetWishListItems()
        {
            var wishListItemsInString = Request.Cookies[WISHLIST];
            var wishListItems = new List<WishListCookieItemModel>();
            if (!string.IsNullOrEmpty(wishListItemsInString))
            {
                wishListItems = JsonConvert.DeserializeObject<List<WishListCookieItemModel>>(wishListItemsInString) ?? [];
            }
            return wishListItems;
        }
        public WishListViewModel GetWishListViewModel(List<WishListCookieItemModel> wishListCookies)
        {
            var wishListViewModel = new WishListViewModel();
            var wishListItemViewModels = new List<WishListItemViewModel>();
            foreach (var item in wishListCookies)
            {
                var products = _context.Products.Find(item.ProductId);
                if (products == null)
                    continue;

                wishListItemViewModels.Add(new WishListItemViewModel
                {
                    Id = products.Id,
                    Name = products.Name,
                    Price = products.Price
                });

            }
            wishListViewModel.CountWishList = wishListItemViewModels.Count;
            wishListViewModel.WishListItems = wishListItemViewModels;

            return wishListViewModel;
        }
    }
}
