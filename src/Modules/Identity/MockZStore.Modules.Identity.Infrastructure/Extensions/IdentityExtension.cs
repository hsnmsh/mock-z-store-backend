using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MockZStore.Modules.Identity.Infrastructure.Contexts;
using MockZStore.Modules.Identity.Service.Entities;

namespace MockZStore.Modules.Identity.Infrastructure.Extensions
{
    public static class IdentityExtension
    {
        public static IServiceCollection AddUserDbContext(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<Contexts.UsersContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = false;

                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<UsersContext>()
            .AddDefaultTokenProviders();

            return services;
        }
    }
}
