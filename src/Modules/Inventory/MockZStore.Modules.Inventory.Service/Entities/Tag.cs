using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.Modules.Inventory.Service.Entities
{
    public class Tag : BaseEntity<string>
    {
        public string? Name { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
