namespace PetShop.Data.Entities
{
    public class Tag : Base
    {
        public required string Name { get; set; }
        public List<ProductTag> ProductTags { get; set; } = [];
    }
    public class Bio : Base
    {
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? Description { get; set; }
        public string? Logo { get; set; }
    }
    public class Social : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }

    }
}
