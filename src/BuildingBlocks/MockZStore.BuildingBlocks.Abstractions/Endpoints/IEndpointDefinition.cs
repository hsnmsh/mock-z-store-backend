using Microsoft.AspNetCore.Routing;

namespace MockZStore.BuildingBlocks.Abstractions.Endpoints;

/// <summary>
/// Defines a set of minimal API endpoints to be mapped into an application's endpoint route builder.
/// Implement this in the endpoints projects to group related minimal APIs (for a module or feature).
/// The implementation should map routes and wire them to the gateway processor so the flow becomes:
/// endpoint -> gateway processor -> pipeline -> handler
/// </summary>
public interface IEndpointDefinition
{
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
