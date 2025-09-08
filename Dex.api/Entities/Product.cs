namespace Dex.api.Entities
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string? Image { get; set; }

        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
