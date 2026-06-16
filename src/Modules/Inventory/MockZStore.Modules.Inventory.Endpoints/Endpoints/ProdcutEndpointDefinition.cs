using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MockZStore.BuildingBlocks.Abstractions;
using MockZStore.BuildingBlocks.Abstractions.CustomAttributes;
using MockZStore.BuildingBlocks.Abstractions.Endpoints;
using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Features.AddProduct;
using MockZStore.Modules.Inventory.Service.Features.GetProductById;
using MockZStore.Modules.Inventory.Service.Features.GetProductImage;
using MockZStore.Modules.Inventory.Service.Features.GetProducts;
using MockZStore.Modules.Inventory.Service.Features.UpdateProduct;
using MockZStore.Modules.Inventory.Service.Models;
using System.Text.Json;

namespace MockZStore.Modules.Inventory.Endpoints.Endpoints
{
    public class ProductEndpointDefinition : IEndpointDefinition
    {
        private const string Tag = "Product";

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            // POST /product
            // Inputs:
            //   - Body: JSON -> AddProductCommand (e.g. { name, description, price, availableQuantity, images, sku, data })
            //   - CancellationToken (injected)
            // Output:
            //   - 200 OK with int body -> created product id
            endpoints.MapPost("/product", async
            (
                [FromForm] string payload,
                [FromForm] IFormFileCollection files,
                IGatewayProcessor gateway,
                CancellationToken cancellationToken
            ) =>
            {
                var productCommand = JsonSerializer.Deserialize<AddProductCommand>(payload, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (productCommand is null)
                {
                    return Results.BadRequest("Invalid payload");
                }

                productCommand.Images = files;

                var result = await gateway.ProcessAsync<AddProductCommand, ProductResponseDto>(productCommand);

                return Results.Ok(result);
            })
               .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
              .WithSummary("Add a new product")
              .WithDescription("Add a new product")
              .WithTags(Tag)
              .Produces<int>(StatusCodes.Status200OK)
              .Produces(StatusCodes.Status401Unauthorized)
              .Produces(StatusCodes.Status403Forbidden)
              .DisableAntiforgery();

            // GET /product
            // Inputs (query):
            //   - searchKey (string, optional) -> text filter
            //   - size (int, optional, default 10) -> page size
            //   - index (int, optional, default 0) -> page index (zero-based)
            // Output:
            //   - 200 OK with PaginatedEntities<ProductDto> -> paged list of products
            endpoints.MapGet("/product",
               async
                (
                    IGatewayProcessor gateway,
                    CancellationToken cancellationToken,
                    [FromQuery] string? searchKey = null,
                    [FromQuery] int size = 10,
                    [FromQuery] int index = 0
                ) =>
               {
                   var query = new GetProductsQuery
                   {
                       SearchKey = searchKey,
                       Size = size,
                       Index = index
                   };

                   var result = await gateway.ProcessAsync<GetProductsQuery, PaginatedEntities<ProductDto>>(query);

                   return Results.Ok(result);
               })
                .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
               .WithSummary("Get products")
               .WithDescription("Get products")
               .WithTags(Tag)
               .Produces<PaginatedEntities<ProductDto>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status401Unauthorized)
               .Produces(StatusCodes.Status403Forbidden);


            endpoints.MapGet("/product/image/{imageName}",
            async (
                IGatewayProcessor gateway,
                CancellationToken cancellationToken,
                [FromRoute] string imageName
            ) =>
            {
                var query = new GetProductImageQuery
                {
                    ImagePath = imageName
                };

                var stream = await gateway.ProcessAsync<GetProductImageQuery, Stream>(query);

                return Results.File(
                    stream,
                    contentType: "image/jpeg"); // or image/png
            })
            .WithMetadata(new IgnoreRequestResponseLoggingMiddlewareAttribute())
            .WithSummary("Get product image")
            .WithDescription("Get product image")
            .WithTags(Tag);

            // GET /product/{Id}
            // Inputs:
            //   - Route: Id (string) -> product identifier
            // Output:
            //   - 200 OK with GetProductByIdResponse or null if not found
            endpoints.MapGet("/product/{Id}", async ([FromRoute] string Id, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var query = new GetProductByIdQuery { ProductId = Id };
                var result = await gateway.ProcessAsync<GetProductByIdQuery, GetProductByIdResponse?>(query);

                return Results.Ok(result);

            })
             .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
             .WithSummary("Get product by id")
            .WithDescription("Get product by id")
            .WithTags(Tag)
            .Produces<GetProductByIdResponse?>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            endpoints.MapPut("/product", async
            (
                [FromForm] string payload,
                [FromForm] IFormFileCollection files,

                IGatewayProcessor gateway,
                CancellationToken cancellationToken
            ) =>
            {
                var productCommand = JsonSerializer.Deserialize<UpdateProductCommand>(payload, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (productCommand is null)
                {
                    return Results.BadRequest("Invalid payload");
                }

                productCommand.Images = files;

                var result = await gateway.ProcessAsync<UpdateProductCommand, bool>(productCommand);

                return Results.Ok(result);
            })
               .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
              .WithSummary("Update  product")
              .WithDescription("Update product")
              .WithTags(Tag)
              .Produces<int>(StatusCodes.Status200OK)
              .Produces(StatusCodes.Status401Unauthorized)
              .Produces(StatusCodes.Status403Forbidden)
              .DisableAntiforgery();

        }
    }
}
