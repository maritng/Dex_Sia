namespace Dex.api.Entities
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string Name { get; set; } = default!;

        [System.Text.Json.Serialization.JsonIgnore]
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
