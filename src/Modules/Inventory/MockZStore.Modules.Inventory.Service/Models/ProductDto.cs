namespace MockZStore.Modules.Inventory.Service.Models
{
    public class ProductDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int AvailableQuantity { get; set; }
    }
}
