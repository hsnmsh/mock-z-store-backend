using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MockZStore.BuildingBlocks.Abstractions;
using MockZStore.BuildingBlocks.Abstractions.Endpoints;
using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Inventory.Service.Features.AddTag;
using MockZStore.Modules.Inventory.Service.Features.DeleteTag;
using MockZStore.Modules.Inventory.Service.Features.GetTagById;
using MockZStore.Modules.Inventory.Service.Features.GetTags;
using MockZStore.Modules.Inventory.Service.Features.Lookup;
using MockZStore.Modules.Inventory.Service.Features.QueryResponses;
using MockZStore.Modules.Inventory.Service.Features.UpdateTag;
using MockZStore.Modules.Inventory.Service.Models;
using System.Text.Json;

namespace MockZStore.Modules.Inventory.Endpoints.Endpoints
{
    public class TagEndpointDefinition : IEndpointDefinition
    {
        private const string Tag = "Tag";
        /// <summary>
        /// Defines HTTP endpoints for Tag operations.
        /// Routes:
        /// - POST   /tag           -> AddTagCommand -> returns <see cref="int"/> (created count)
        /// - PUT    /tag           -> UpdateTagCommand -> returns <see cref="bool"/> (success)
        /// - DELETE /tag/{Id}      -> DeleteTagCommand -> returns <see cref="bool"/> (success)
        /// - GET    /tag           -> GetTagsQuery -> returns <see cref="PaginatedEntities{TagDto}"/> (paged list)
        /// - GET    /tag/{Id}      -> GetTagByIdQuery -> returns <see cref="TagDto"/> or null
        /// All endpoints forward processing to <see cref="IGatewayProcessor"/> and may produce
        /// 200 (OK), 401 (Unauthorized) and 403 (Forbidden).
        /// </summary>
        /// <param name="endpoints">Endpoint route builder provided by the host.</param>
        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/tag", async
            (
                [FromForm] string tagNames,
                IFormFile? file,
                IGatewayProcessor gateway,
                CancellationToken cancellationToken
            ) =>
            {
                var tags = JsonSerializer.Deserialize<IEnumerable<string>>(tagNames);

                await using var stream = file?.OpenReadStream() ?? Stream.Null;

                var command = new AddTagCommand
                {
                    TagNames = tags ?? Array.Empty<string>(),
                    FileName = file?.FileName,
                    ContentType = file?.ContentType,
                    Content = stream
                };

                var result = await gateway.ProcessAsync<AddTagCommand, int>((command));

                return Results.Ok(result);
            })
               .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
              .WithSummary("Add a new tag")
              .WithDescription("Add a new tag")
              .WithTags(Tag)
              .Produces<int>(StatusCodes.Status200OK)
              .Produces(StatusCodes.Status401Unauthorized)
              .Produces(StatusCodes.Status403Forbidden)
              .DisableAntiforgery();

            endpoints.MapPut("/tag", async (UpdateTagCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<UpdateTagCommand, bool>((command));

                return Results.Ok(result);
            })
              .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
             .WithSummary("Update an existing tag")
             .WithDescription("Update an existing tag")
             .WithTags(Tag)
             .Produces<bool>(StatusCodes.Status200OK)
             .Produces(StatusCodes.Status401Unauthorized)
             .Produces(StatusCodes.Status403Forbidden);

            endpoints.MapDelete("/tag/{Id}", async ([FromRoute] string Id, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<DeleteTagCommand, bool>((new DeleteTagCommand { TagId = Id }));

                return Results.Ok(result);
            })
             .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
            .WithSummary("Delete an existing tag")
            .WithDescription("Delete an existing tag")
            .WithTags(Tag)
            .Produces<bool>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            endpoints.MapGet("/tag/lookup", async (IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<LookupQuery, InventoryLookupResponseDto>(new LookupQuery
                {
                    LookupType = "tag",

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

            endpoints.MapGet("/tag",
           async
            (
                IGatewayProcessor gateway,
                CancellationToken cancellationToken,
                [FromQuery] string? searchKey = null,
                [FromQuery] int size = 10,
                [FromQuery] int index = 0
            ) =>
            {
                var query = new GetTagsQuery
                {
                    SearchKey = searchKey,
                    Size = size,
                    Index = index
                };

                var result = await gateway.ProcessAsync<GetTagsQuery, PaginatedEntities<TagDto>>(query);

                return Results.Ok(result);
            })
            .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
           .WithSummary("Get tags")
           .WithDescription("Get tags")
           .WithTags(Tag)
           .Produces<PaginatedEntities<TagDto>>(StatusCodes.Status200OK)
           .Produces(StatusCodes.Status401Unauthorized)
           .Produces(StatusCodes.Status403Forbidden);

            endpoints.MapGet("/tag/{Id}", async ([FromRoute] string Id, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
            {
                var query = new GetTagByIdQuery { TagId = Id };
                var result = await gateway.ProcessAsync<GetTagByIdQuery, TagDto?>(query);

                return Results.Ok(result);

             })
             .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageInventory}" })
             .WithSummary("Get tag by id")
            .WithDescription("Get tag by id")
            .WithTags(Tag)
            .Produces<TagDto?>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);
        }
    }
}
