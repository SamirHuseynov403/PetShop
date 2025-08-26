using Microsoft.EntityFrameworkCore;
using PetShop.Data.Entities;

namespace PetShop.Data.DataContext
{
    public class AppDbContext:DbContext
    {
        private readonly AppDbContext _con;
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Bio> Bios { get; set; }
        public DbSet<Social> Socials { get; set; }
    }
}
