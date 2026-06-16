using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions
{
    public static class FileStorageExtensions
    {
        public static IServiceCollection AddAzureBlobStorageService(this IServiceCollection services)
        {
            services.AddScoped<Azure.Storage.Blobs.BlobServiceClient>(sp =>
            {
                var configuration = sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
                var connectionString = configuration["azureBlobStorageConnectionString"];

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("Azure Blob Storage connection string is not configured. Please set the 'azureBlobStorageConnectionString' environment variable.");
                }

                var options = new BlobClientOptions(BlobClientOptions.ServiceVersion.V2023_11_03);
                return new Azure.Storage.Blobs.BlobServiceClient(connectionString, options);
            });

            services.AddScoped<Abstractions.FileStorage.IImageStorageService, FileStorage.AzureBlobStorageService>();

            return services;
        }
    }
}
