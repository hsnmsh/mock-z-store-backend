namespace MockZStore.Modules.Inventory.Service.Features.GetProductById
{
    public record GetProductByIdResponse
    (
        string Id,
        string? Name,
        string? Description,
        decimal Price,
        int AvailableQuantity,
        string? CategoryId,
        IEnumerable<string>? TagIds,
        IEnumerable<string>? Images,
        string? Sku,
        IDictionary<string, string>? Data
    );
}
