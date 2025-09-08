namespace Dex.api.Dto
{
    public class ProductDto
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string? Image { get; set; }
        public List<int>? categoryIDs { get; set; }

    }
}
