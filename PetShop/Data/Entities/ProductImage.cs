namespace PetShop.Data.Entities
{
    public class ProductImage : Base
    {
        public required string Name { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
