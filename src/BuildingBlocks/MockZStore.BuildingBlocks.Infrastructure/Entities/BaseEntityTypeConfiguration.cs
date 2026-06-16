using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.BuildingBlocks.Infrastructure.Generators;

namespace MockZStore.BuildingBlocks.Infrastructure.Entities
{
    public abstract class BaseEntityTypeConfiguration<IdType, TEntity> :
        IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity<IdType>
    {

        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(e => e.Id);

            if(typeof(IdType) == typeof(string))
            {
                builder.Property(e => e.Id).HasValueGenerator<GuidStringGenerator>();
            }
            else
            {
                builder.Property(e => e.Id).ValueGeneratedOnAdd();
            }

            builder.Property(e => e.CreatedBy);
            builder.Property(e => e.CreatedAt);
            builder.Property(e => e.UpdatedBy);
            builder.Property(e => e.UpdatedAt);
        }
    }
}
