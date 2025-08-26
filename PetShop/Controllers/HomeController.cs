using Microsoft.AspNetCore.Mvc;
using PetShop.Data.DataContext;
using PetShop.Models;
using PetShop.Models.ViewModels;
using System.Diagnostics;

namespace PetShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var listSliders = _context.Sliders.ToList();
            var listCategories = _context.Categories.ToList();
            var listProducts = _context.Products
                .Take(4)
                .ToList();
            var listBest = _context.Products
                .OrderByDescending(p => p.Price)
                .Take(4)
                .ToList();
            int countProducts = _context.Products.Count();

            var list = new HomeViewModel
            {
                Sliders = listSliders,
                Categories = listCategories,
                Products = listProducts,
                bestSellingProducts = listBest,
                CountProducts = countProducts
            };

            return View(list);
        }
        public IActionResult Partial(int skip = 0, int take = 0)
        {

            var listProducts = _context.Products
                .OrderBy(p => p.Id)   // sabit sıralama vacibdir
                .Skip(skip)
                .Take(take)
                .ToList();
            return PartialView("_PartialViewProductsForHome", listProducts);

        }
    }
}
