using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Inventory.Service.Entities
{
    public class Product : BaseEntity<string>
    {
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Sku { get; set; }
        public string? Description { get; set; }

        public string? Data { get; set; }

        public int AvailableQuantity { get; set; }

        public string Images { get; set; } = string.Empty;

        public string? CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}
