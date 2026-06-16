namespace MockZStore.BuildingBlocks.Abstractions.Models
{
    public record LookupDto<IdType>(IdType Value, string Text);
}
