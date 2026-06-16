using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MockZStore.Modules.Identity.Infrastructure.Extensions;
using MockZStore.Modules.Identity.Service.Entities;

namespace MockZStore.Modules.Identity.Infrastructure.Contexts
{
    public class UsersContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Gender> Gender { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Client> Client { get; set; }

        public UsersContext(DbContextOptions<UsersContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(UsersContext).Assembly);
            builder.SeedGenderRows();
            builder.SeedRolesRows();

        }
    }
}
