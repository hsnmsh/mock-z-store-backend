namespace MockZStore.BuildingBlocks.Abstractions.Models
{
    public abstract class LookupEntity : BaseEntity<int>
    {
        public string Code { get; set; } = default!;

        public string Value { get; set; } = default!;

    }
}
