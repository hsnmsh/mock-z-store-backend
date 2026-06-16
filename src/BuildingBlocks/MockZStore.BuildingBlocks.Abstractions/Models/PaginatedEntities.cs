namespace MockZStore.BuildingBlocks.Abstractions.Models
{
    public record PaginatedEntities<T>
    (
        IEnumerable<T> Items,
        int Index,
        int Size,
        int TotalCount
    );
}
