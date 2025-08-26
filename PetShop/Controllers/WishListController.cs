using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PetShop.Data.DataContext;
using PetShop.Models;

namespace PetShop.Controllers
{
    public class WishListController : Controller
    {
        private readonly AppDbContext _context;

        public WishListController(AppDbContext context)
        {
            _context = context;
        }

        const string WISHLIST = "WishList";
        public IActionResult Index()
        {
            var listWish = GetWishListItems();

            return View(listWish);
        }
        public IActionResult AddtoWishList(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return BadRequest();

            var wishListItems = AddWishListItemToWishList(id);
            var jsonWishList = JsonConvert.SerializeObject(wishListItems);
            Response.Cookies.Append(WISHLIST, jsonWishList, new CookieOptions { Expires = DateTimeOffset.Now.AddDays(1) });
            var wishListViewModel = GetWishListViewModel(wishListItems);
            return Json(wishListViewModel);
        }
        public IActionResult InitWishList()
        {
            var wishListItems = GetWishListItems();
            var wishListViewModel = GetWishListViewModel(wishListItems);
            return Json(wishListViewModel);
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
        public List<WishListCookieItemModel> AddWishListItemToWishList(int id)
        {
            var wishListItems = GetWishListItems();

            wishListItems.Add(new WishListCookieItemModel { ProductId = id });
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
