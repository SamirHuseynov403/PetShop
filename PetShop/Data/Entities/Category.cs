namespace PetShop.Data.Entities
{
    public class Category : Base
    {
        public required string Name { get; set; }
        public List<Product> Products { get; set; } = new();
    }
}
