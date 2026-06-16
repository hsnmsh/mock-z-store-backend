using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MockZStore.BuildingBlocks.Abstractions;
using MockZStore.Modules.Identity.Service;
using MockZStore.Modules.Identity.Service.Entities;

namespace MockZStore.Modules.Identity.Infrastructure.Extensions
{
    public static class ModelBuilderExtension
    {
        public static void SeedGenderRows(this ModelBuilder modelBuilder)
        {
            var genders = new List<Gender>()
            {
                new Gender
                {
                    Id = 1,
                    Code = "M",
                    Value = "Male"
                },
                new Gender
                {
                    Id = 2,
                    Code = "F",
                    Value = "Female"
                }
            };

            modelBuilder.Entity<Gender>().HasData(genders);

        }

        public static void SeedRolesRows(this ModelBuilder modelBuilder)
        {
            var roles = new List<IdentityRole>()
            {
                new IdentityRole
                {
                    Id = "3e85a18d-3d83-447c-a334-3e1a57d9c54e",
                    ConcurrencyStamp = "3e85a18d-3d83-447c-a334-3e1a57d9c54e",
                    Name = Roles.Admin,
                    NormalizedName = Roles.Admin.ToUpper(),
                },
                new IdentityRole
                {
                    Id = "3e85a18d-3d83-447c-a334-3e1a57d9c54f",
                    ConcurrencyStamp = "3e85a18d-3d83-447c-a334-3e1a57d9c54f",
                    Name = Roles.ManageUser,
                    NormalizedName = Roles.ManageUser.ToUpper(),
                },
                new IdentityRole
                {
                    Id = "779da4f1-108c-4fb9-9623-b2727053ad6a",
                    ConcurrencyStamp = "779da4f1-108c-4fb9-9623-b2727053ad6a",
                    Name = Roles.ManageInventory,
                    NormalizedName = Roles.ManageInventory.ToUpper(),
                }
            };

            modelBuilder.Entity<IdentityRole>().HasData(roles);

        }
    }

}
