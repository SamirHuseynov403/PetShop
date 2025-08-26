using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetShop.Data.DataContext;

namespace PetShop.Components.Footer
{
    public class FooterViewComponent: ViewComponent
    {
        private readonly AppDbContext _context;

        public FooterViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bios = await _context.Bios.FirstOrDefaultAsync();
            var socials = await _context.Socials.ToListAsync();
            ViewBag.Bio = bios;
            ViewBag.Socials = socials;
            return View();
        }
    }
}
