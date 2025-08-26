using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.Data.DataContext;
using PetShop.Data.Entities;
using PetShop.Models.ViewModels;

namespace PetShop.Controllers
{
    public class SingleProductController : Controller
    {
        private readonly AppDbContext _context;

        public SingleProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductTags)
                .ThenInclude(pt => pt.Tag)
                .FirstOrDefault(p => p.Id == id);

            var productImages = _context.ProductImages.Where(pi => pi.ProductId == id).ToList();

            if (product == null) return NotFound();

            var listProduct = new SingleProductViewModel
            {
                Product = product,
                ProductImages = productImages
            };
            return View("Index",listProduct);
        }
    }
}
