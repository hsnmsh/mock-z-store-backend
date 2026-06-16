using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using MockZStore.BuildingBlocks.Abstractions.Registrations;
using MockZStore.BuildingBlocks.Abstractions.Repositories;
using MockZStore.BuildingBlocks.Notifications.Extensions;
using MockZStore.Modules.Identity.Infrastructure.Contexts;
using MockZStore.Modules.Identity.Infrastructure.Extensions;
using MockZStore.Modules.Identity.Infrastructure.Repositories;
using MockZStore.Modules.Identity.Service;
using MockZStore.Modules.Identity.Service.Repositories;
using MockZStore.Modules.Identity.Service.Services;
using MockZStore.Modules.Identity.Templates;
using System.Text;

namespace MockZStore.Modules.Identity.Endpoints
{
    public class IdentityRegistration : IModuleRegistration
    {
        public void Configure(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            var contexts = services.GetServices<UsersContext>();

            foreach (var context in contexts)
            {
                context.Database.Migrate();
            }
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup($"/api/v1/{Constants.ModuleName}");
            var def = new Endpoints.IdentityEndpointDefinition();

            def.MapEndpoints(group);
        }

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("Connection string 'IdentityDatabase' not found.");

            services.AddUserDbContext(connectionString);
            string providerUrl = configuration?.GetSection("Jwt")["Audience"]?.ToString()!;
            string signingKey = configuration?.GetSection("Jwt")["SigningSecret"]?.ToString()!;
            string issuer = configuration?.GetSection("Jwt")["Issuer"]?.ToString()!;



            if (string.IsNullOrWhiteSpace(providerUrl))
            {
                throw new ArgumentNullException("JWT provider URL is not configured.");
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = providerUrl;
                options.TokenValidationParameters = new()
                {
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = issuer,
                    ValidAudience = providerUrl,

                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    ValidateAudience = false
                };
            });

            services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromMinutes(10);
            });

            services.AddAuthorization();

            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IUserServiceRepository, UserServiceRepository>();
            services.AddScoped<ILookupRepository, IdentityLookupRepository>();

            services.AddSingleton<Endpoints.IdentityEndpointDefinition>();

            services.AddTemplateRenderer();
            services.AddRazorTemplating();
            services.AddControllersWithViews().AddApplicationPart(typeof(IdentityTemplateRoot).Assembly);
            services.AddRazorPages();
            var emailSettings = configuration?.GetSection("EmailSettings").Get<EmailSettings>();
            services.AddOptions<EmailSettings>().BindConfiguration("EmailSettings");
            services.AddEmailNotifications(emailSettings!);
        }
}}
