namespace crmproj.Models
{
    public class Shoe
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public double Price { get; set; }
        public string ImageUrl { get; set; } = "https://via.placeholder.com/300";
        public string Category { get; set; } = "Sneakers";
        public string Description { get; set; } = string.Empty;

        // NEW PROPERTY
        public int Stock { get; set; } = 20;
    }
}