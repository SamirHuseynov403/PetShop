using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PetShop.Data.DataContext;
using PetShop.Models;
using System.Drawing.Text;

namespace PetShop.Controllers
{
    public partial class BasketController : Controller
    {
        private readonly AppDbContext _context;

        public BasketController(AppDbContext context)
        {
            _context = context;
        }

        const string BASKETKEY = "Basket";
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AddtoBasket(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return BadRequest();

            var basketItems = AddBasketItemToBAsket(id);
            var jsonBasket = JsonConvert.SerializeObject(basketItems);
            Response.Cookies.Append(BASKETKEY, jsonBasket, new CookieOptions { Expires = DateTimeOffset.Now.AddDays(1) });
            //return Json(new { success = true, count = basketItems.Count });
            var basketViewModel = GetBasketViewModel(basketItems);
            return Json(basketViewModel);
        }
        public IActionResult InitBasket()
        {
            var basketItems = GetBasketItems();
            var basketViewModel = GetBasketViewModel(basketItems);
            return Json(basketViewModel);
        }
        public List<BasketCookieItemModel> GetBasketItems()
        {
            var basketItemsInString = Request.Cookies[BASKETKEY];
            var basketItems = new List<BasketCookieItemModel>();
            if (!string.IsNullOrEmpty(basketItemsInString))
            {
                basketItems = JsonConvert.DeserializeObject<List<BasketCookieItemModel>>(basketItemsInString) ?? [];
            }
            return basketItems;
        }
        public List<BasketCookieItemModel> AddBasketItemToBAsket(int id)
        {
            var basketItems = GetBasketItems();
            var basketItem = basketItems.FindIndex(x => x.ProductId == id);
            if (basketItem >= 0)
            {
                basketItems[basketItem].Count++;
            }
            else
            {
                basketItems.Add(new BasketCookieItemModel { ProductId = id });
            }
            return basketItems;
        }
        public BasketViewModel GetBasketViewModel(List<BasketCookieItemModel> basketCookies)
        {
            var basketViewModel = new BasketViewModel();
            var basketItemViewModels = new List<BasketItemViewModel>();
            foreach (var item in basketCookies)
            {
                var products = _context.Products.Find(item.ProductId);
                if (products == null)
                    continue;

                basketItemViewModels.Add(new BasketItemViewModel
                {
                    Id = products.Id,
                    Name = products.Name,
                    count = item.Count,
                    Price = products.Price
                });

            }

            basketViewModel.BasketItems = basketItemViewModels;
            basketViewModel.Count = basketItemViewModels.Sum(x => x.count);
            basketViewModel.TotalPrice = basketItemViewModels.Sum(x => x.Price * x.count);

            return basketViewModel;
        }
    }
}
