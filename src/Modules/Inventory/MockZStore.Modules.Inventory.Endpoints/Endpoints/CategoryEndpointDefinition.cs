using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MockZStore.BuildingBlocks.Abstractions;
using MockZStore.BuildingBlocks.Abstractions.Endpoints;
using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Features.AddCategory;
using MockZStore.Modules.Inventory.Service.Features.DeleteCategory;
using MockZStore.Modules.Inventory.Service.Features.GetCategories;
using MockZStore.Modules.Inventory.Service.Features.GetCategoryById;
using MockZStore.Modules.Inventory.Service.Features.Lookup;
using MockZStore.Modules.Inventory.Service.Features.QueryResponses;
using MockZStore.Modules.Inventory.Service.Features.UpdateCategory;
using MockZStore.Modules.Inventory.Service.Models;
using System.Text.Json;

namespace MockZStore.Modules.Inventory.Endpoints.Endpoints
{
    public class CategoryEndpointDefinition : IEndpointDefinition
    {
        private const string Tag = "Category";
        /// <summary>
        /// Defines HTTP endpoints for Category operations.
        /// Routes:
        /// - POST   /category           -> AddCategoryCommand -> returns <see cref="int"/> (created id)
        /// - PUT    /category           -> UpdateCategoryCommand -> returns <see cref="bool"/> (success)
        /// - DELETE /category/{Id}      -> DeleteCategoryCommand -> returns <see cref="bool"/> (success)
        /// - GET    /category           -> GetCategoriesQuery -> returns <see cref="PaginatedEntities{CategoryDto}"/> (paged list)
        /// - GET    /category/{Id}      -> GetCategoryByIdQuery -> returns <see cref="CategoryDto"/> or null
        /// All endpoints forward processing to <see cref="IGatewayProcessor"/> and may produce
        /// 200 (OK), 401 (Unauthorized) and 403 (Forbidden).
        /// </summary>
        /// <param name="endpoints">Endpoint route builder provided by the host.</param>
        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            // POST /category
            // Inputs:
            //   - Body: JSON -> AddCategoryCommand (e.g. { name, description })
            //   - CancellationToken (injected)
            // Output:
            //   - 200 OK with int body -> created category id
            endpoints.MapPost("/category", async
            (
                [FromForm] string categoryNames,
                IFormFile? file,
                IGatewayProcessor gateway,
                CancellationToken cancellationToken
            ) =>
            {
                var categories = JsonSerializer.Deserialize<IEnumerable<string>>(categoryNames);

                await using var stream = file?.OpenReadStream() ?? Stream.Null;

                var command = new AddCategoryCommand
                {
                    CategoryNames = categories ?? Array.Empty<string>(),
                    FileName = file?.FileName,
                    ContentType = file?.ContentType,
                    Content = stream
                };

                var result = await gateway.ProcessAsync<AddCategoryCommand, int>((command));

                return Results.Ok(result);
            })
               .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
              .WithSummary("Add a new category")
              .WithDescription("Add a new category")
              .WithTags(Tag)
              .Produces<int>(StatusCodes.Status200OK)
              .Produces(StatusCodes.Status401Unauthorized)
              .Produces(StatusCodes.Status403Forbidden)
              .DisableAntiforgery();

            // PUT /category
            // Inputs:
            //   - Body: JSON -> UpdateCategoryCommand (must include identifier and fields to update)
            // Output:
            //   - 200 OK with bool body -> true if update succeeded
            endpoints.MapPut("/category", async (UpdateCategoryCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<UpdateCategoryCommand, bool>((command));

                return Results.Ok(result);
            })
              .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
             .WithSummary("Update an existing category")
             .WithDescription("Update an existing category")
             .WithTags(Tag)
             .Produces<bool>(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status401Unauthorized)
             .Produces(StatusCodes.Status403Forbidden);

            // DELETE /category/{Id}
            // Inputs:
            //   - Route: Id (string) -> category identifier
            // Output:
            //   - 200 OK with bool body -> true if delete succeeded
            endpoints.MapDelete("/category/{Id}", async ([FromRoute] string Id, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<DeleteCategoryCommand, bool>((new DeleteCategoryCommand { CategoryId = Id }));

                return Results.Ok(result);
            })
             .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
            .WithSummary("Delete an existing category")
            .WithDescription("Delete an existing category")
            .WithTags(Tag)
            .Produces<bool>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            endpoints.MapGet("category/lookup", async (IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<LookupQuery, InventoryLookupResponseDto>(new LookupQuery
                {
                    LookupType = "category",

                }, cancellationToken);

                return Results.Ok(result);
            })
           .WithTags(Tag)
           .WithSummary("Lookup reference data")
           .WithDescription(
               """
                **Query**
                - `lookupType` (string, required) — type of lookup to load.

                **Response** — `200 OK` with `InventoryLookupResponseDto`: `lookups`, a list of `LookupDto<string>` items (`value`, `text`).
                """)
            .Produces<InventoryLookupResponseDto>(StatusCodes.Status200OK);

            // GET /category
            // Inputs (query):
            //   - searchKey (string, optional) -> text filter
            //   - size (int, optional, default 10) -> page size
            //   - index (int, optional, default 0) -> page index (zero-based)
            // Output:
            //   - 200 OK with PaginatedEntities<CategoryDto> -> paged list of categories
            endpoints.MapGet("/category", 
           async 
            (
                IGatewayProcessor gateway, 
                CancellationToken cancellationToken,
                [FromQuery] string? searchKey = null, 
                [FromQuery] int size = 10, 
                [FromQuery] int index = 0
            ) =>
            {
                var query = new GetCategoriesQuery
                {
                    SearchKey = searchKey,
                    Size = size,
                    Index = index
                };

                var result = await gateway.ProcessAsync<GetCategoriesQuery, PaginatedEntities<CategoryDto>>(query);

                return Results.Ok(result);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
           .WithSummary("Get categories")
           .WithDescription("Get categories")
           .WithTags(Tag)
           .Produces<PaginatedEntities<CategoryDto>>(StatusCodes.Status200OK)
           .Produces(StatusCodes.Status401Unauthorized)
           .Produces(StatusCodes.Status403Forbidden);

            // GET /category/{Id}
            // Inputs:
            //   - Route: Id (string) -> category identifier
            // Output:
            //   - 200 OK with CategoryDto or null if not found
            endpoints.MapGet("/category/{Id}", async ([FromRoute] string Id, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var query = new GetCategoryByIdQuery { CategoryId = Id };
                var result = await gateway.ProcessAsync<GetCategoryByIdQuery, CategoryDto?>(query);

                return Results.Ok(result);
               
             })
             .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
             .WithSummary("Get category by id")
            .WithDescription("Get category by id")
            .WithTags(Tag)
            .Produces<CategoryDto?>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);
        }
    }
}
