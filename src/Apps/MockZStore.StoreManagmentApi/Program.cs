using Microsoft.Extensions.DependencyModel;
using MockZStore.BuildingBlocks.Abstractions.Registrations;
using MockZStore.BuildingBlocks.Infrastructure.Extensions;
using Serilog;
using Serilog.Events;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

builder.Host.UseSerilog((context, services, configuration) => configuration
      .ReadFrom.Configuration(context.Configuration) // Read config from appsettings.json
      .ReadFrom.Services(services) // Integrate with DI
      .Enrich.FromLogContext()
      .WriteTo.Console(),
    preserveStaticLogger: true);

builder.Services.AddCors(action =>
{
    action.AddPolicy("store-managment-cors", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHttpContextAccessor();



var projectAssemblies = DependencyContext.Default?
    .RuntimeLibraries
    .Where(lib => lib.Type == "project")
    .Select(lib => Assembly.Load(new AssemblyName(lib.Name)))
    .ToArray() ?? Array.Empty<Assembly>();


// Discover module registration types from project assemblies
var moduleTypes = projectAssemblies
    .SelectMany(a => a.GetTypes().Where(t => typeof(IModuleRegistration).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract))
    .ToArray();

builder.Services.AddBuildingBlocksInfrastructure(builder.Configuration, projectAssemblies);

LoadModuleConfigurations(builder);
var moduleInstances = new List<IModuleRegistration>();

foreach (var mt in moduleTypes)
{

    if (Activator.CreateInstance(mt) is IModuleRegistration instance)
    {
        instance.RegisterServices(builder.Services, builder.Configuration);
        moduleInstances.Add(instance);
    }

}

var app = builder.Build();

app.UseCors("store-managment-cors");
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        options.RoutePrefix = ""; // serve at root: http://localhost:5000/
    });
}

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.UseRequestResponseLogging();
app.UseHttpsRedirection();
app.MigrateDatabase();


// Map module endpoints
foreach (var module in moduleInstances)
{
    module.MapEndpoints(app);
}

// Allow modules to perform any final configuration
foreach (var module in moduleInstances)
{
    module.Configure(app);
}

app.Run();

static void LoadModuleConfigurations(WebApplicationBuilder builder)
{
    var env = builder.Environment;

    var srcDirectory = builder.Environment.ContentRootPath;

    // remove last folder (App)
    var parentDirectory = Directory.GetParent(srcDirectory)!.FullName;
    var baseDirectory = Directory.GetParent(parentDirectory)!.FullName;


    // append Modules
    var modulesPath = Path.Combine(baseDirectory, "Modules");

    if (!Directory.Exists(modulesPath))
    {
        return;

    }

    var moduleConfigFiles = Directory.GetFiles(
        modulesPath,
        "appsettings.*.json",
        SearchOption.AllDirectories);

    foreach (var file in moduleConfigFiles)
    {
        builder.Configuration.AddJsonFile(
            file,
            optional: true,
            reloadOnChange: true);
    }
}
