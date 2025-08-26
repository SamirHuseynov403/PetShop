using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.Data.DataContext;
using PetShop.Models.ViewModels;

namespace PetShop.Controllers
{
    public class ShopeController : Controller
    {
        private readonly AppDbContext _context;
        public ShopeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var listProducts = _context.Products

                .Take(3)
                .ToList();
            int countProducts = _context.Products.Count();
            var listCategories = _context.Categories.ToList();
            var listTags = _context.Tags.ToList();
                
            var list = new ShopeViewModel
            {
                Products = listProducts,
                CountProducts = countProducts,
                Categories = listCategories,
                Tags = listTags
            };
            return View(list);
        }
        public IActionResult LoadMore(int skip = 0)
        {
            var listProducts = _context.Products
                .Skip(skip)
                .Take(3)
                .ToList();
            int countProducts = _context.Products.Count();

            var list = new ShopeViewModel
            {
                Products = listProducts,
                CountProducts = countProducts,

            };
            return PartialView("_ProductPartial", listProducts);
        }
    }
}
