using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MockZStore.Modules.Identity.Infrastructure.Contexts;

namespace MockZStore.Modules.Identity.Infrastructure.Factories
{
    public class UsersContextFactory : IDesignTimeDbContextFactory<UsersContext>
    {
        public UsersContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UsersContext>();

            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=MockZStore;Username=postgres;Password=admin");

            return new UsersContext(optionsBuilder.Options);
        }
    }
}
