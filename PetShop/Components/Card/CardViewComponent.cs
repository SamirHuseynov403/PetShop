
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PetShop.Data.DataContext;
using PetShop.Models;
using PetShop.Models.ViewModels;
using static PetShop.Controllers.BasketController;

namespace PetShop.Components.Card
{
    public class CardViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        const string BASKETKEY = "Basket";
        public CardViewComponent(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listBasket = GetBasket();
            var listProducts = _context.Products.ToList();
            var list = new List<CardProducts>();

            foreach (var product in listProducts)
            {
                foreach (var item in listBasket)
                {
                    if (product.Id == item.ProductId)
                    {
                        list.Add(new CardProducts
                        {
                            Name = product.Name,
                            Count = item.Count,
                            Price = product.Price*item.Count,
                            ProductId = item.ProductId
                        });
                    }
                }
            }

            var cardViewModel = new CardViewModel
            {
                BasketItems = GetBasket(),
                CardProducts = list,
                ProductCount = list.Sum(x => x.Count),
            };
            return View(cardViewModel);
        }
        public List<BasketCookieItemModel> GetBasket()
        {
            var basketCookie = Request.Cookies[BASKETKEY];
            var basket = new List<BasketCookieItemModel>();
            if (!string.IsNullOrEmpty(basketCookie))
            {
                basket = JsonConvert.DeserializeObject<List<BasketCookieItemModel>>(basketCookie) ?? [];
            }
            return basket;
        }
    }
}
