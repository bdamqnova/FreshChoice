namespace FreshChoice.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int PriceCents { get; set; }
        public string? Allergens { get; set; }
        public int Category { get; set; }

        public string? ImageURL { get; set; }
    }
}
