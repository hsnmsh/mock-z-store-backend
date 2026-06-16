using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Inventory.Service.Entities
{
    public class Category : BaseEntity<string>
    {
        public string? Name { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
