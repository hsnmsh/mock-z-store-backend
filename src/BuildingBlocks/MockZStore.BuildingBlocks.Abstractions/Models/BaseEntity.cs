namespace MockZStore.BuildingBlocks.Abstractions.Models
{
    public abstract class BaseEntity<IdType> : IBaseEntity<IdType>
    {
        public IdType Id { get; set; } = default!;
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
