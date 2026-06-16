using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MockZStore.BuildingBlocks.Infrastructure.Entities;
using MockZStore.Modules.Identity.Service.Entities;

namespace MockZStore.Modules.Identity.Infrastructure.EntitiyConfigurations
{
    public class EmployeeEntityConfiguration : BaseEntityTypeConfiguration<string, Employee>
    {
        public override void Configure(EntityTypeBuilder<Employee> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(e => e.LastName).HasMaxLength(50).IsRequired();
            builder.Property(e => e.Address).HasMaxLength(100);
            builder.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired();
            builder.Property(e => e.Ssns).HasMaxLength(20);
            builder.Property(e => e.GenderId).IsRequired();
            builder.Property(e => e.ApplicationUserId).IsRequired();

            builder.HasOne(e => e.ApplicationUser)
                .WithMany(u => u.Employees)
                .HasForeignKey("ApplicationUserId")
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
