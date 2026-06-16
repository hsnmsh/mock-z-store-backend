using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MockZStore.BuildingBlocks.Abstractions;
using MockZStore.BuildingBlocks.Abstractions.Endpoints;
using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;
using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.Modules.Identity.Service.Features.AssignRoles;
using MockZStore.Modules.Identity.Service.Features.CreateEmployee;
using MockZStore.Modules.Identity.Service.Features.GetEmployee;
using MockZStore.Modules.Identity.Service.Features.GetRoles;
using MockZStore.Modules.Identity.Service.Features.Login;
using MockZStore.Modules.Identity.Service.Features.Lookup;
using MockZStore.Modules.Identity.Service.Features.QueryResponses;
using MockZStore.Modules.Identity.Service.Features.RequestResetPassword;
using MockZStore.Modules.Identity.Service.Features.ResetPassword;
using MockZStore.Modules.Identity.Service.Features.SearchEmployees;
using MockZStore.Modules.Identity.Service.Features.SwitchEmployee;
using MockZStore.Modules.Identity.Service.Features.UpdateEmployee;

namespace MockZStore.Modules.Identity.Endpoints.Endpoints;

public class IdentityEndpointDefinition : IEndpointDefinition
{
    private const string Tag = "Identity";

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/login", async (LoginCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<LoginCommand, LoginResponseDto>(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("Authenticate user")
        .WithDescription(
            """
            **Request body (JSON)** — `LoginCommand`
            - `email` (string, required)
            - `password` (string, required)

            **Response** — `200 OK` with `LoginResponseDto`: access token, optional refresh token, token type, expiry, user display fields, and role names.
            """)
        .Produces<LoginResponseDto>(StatusCodes.Status200OK);


        endpoints.MapGet("/lookup", async ([FromQuery] string lookupType, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<LookupQuery, LookupResponseDto>(new LookupQuery
            {
                LookupType = lookupType,

            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("Lookup reference data")
        .WithDescription(
            """
            **Query**
            - `lookupType` (string, required) — type of lookup to load.

            **Response** — `200 OK` with `LookupResponseDto`: `lookups`, a list of `LookupDto<string>` items (`value`, `text`).
            """)
        .Produces<LookupResponseDto>(StatusCodes.Status200OK);


        endpoints.MapPost("/employee", async (CreateEmployeeCommand createEmployeeCommand, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<CreateEmployeeCommand, CreateEmployeeResponseDto>(new CreateEmployeeCommand
            {
                ConfirmPassword = createEmployeeCommand.ConfirmPassword,
                Email = createEmployeeCommand.Email,
                FirstName = createEmployeeCommand.FirstName,
                LastName = createEmployeeCommand.LastName,
                Password = createEmployeeCommand.Password,
                PhoneNumber = createEmployeeCommand.PhoneNumber,
                DateOfBirth = createEmployeeCommand.DateOfBirth,
                Gender = createEmployeeCommand.Gender

            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("Register employee")
        .WithDescription(
            """
            **Request body (JSON)** — `CreateEmployeeCommand`
            - `firstName`, `lastName`, `email`, `password`, `confirmPassword`, `phoneNumber` (required strings)
            - `gender` (string, optional)
            - `dateOfBirth` (date-time, optional)

            **Response** — `200 OK` with `CreateEmployeeResponseDto`: `userId`, `profileId`.
            """)
        .Produces<CreateEmployeeResponseDto>(StatusCodes.Status200OK);

        endpoints.MapGet("/employees", async (
                [FromQuery] string? searchKey,
                [FromQuery] int index,
                [FromQuery] int size,
                [FromServices] IGatewayProcessor gateway,
                CancellationToken cancellationToken) =>
            {
                var result = await gateway.ProcessAsync<SearchEmployeesQuery, PaginatedEntities<EmployeeDto>>(
                    new SearchEmployeesQuery
                    {
                        SearchKey = searchKey,
                        Index = index,
                        Size = size
                    },
                    cancellationToken);

                return Results.Ok(result);
            })
            .WithTags(Tag)
            .WithSummary("Search employees")
            .WithDescription(
                """
                **Authorization** — Bearer JWT.

                **Query**
                - `searchKey` (optional) — filter by first name, last name, email, or username (case-insensitive).
                - `index` (optional, default 0) — zero-based page index.
                - `size` (optional, default 10) — page size (max 100; values ≤ 0 use 10).

                **Response** — `200 OK` with `PaginatedEntities<EmployeeDto>`: `items`, `index`, `size`, `totalCount`.

                **Errors** — `401` when the token is missing or invalid.
                """)
            .Produces<PaginatedEntities<EmployeeDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization(new AuthorizeAttribute
            {
                AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
            });

        endpoints.MapGet("/employee-info", async ([FromServices] IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<GetEmployeeQuery, GetEmployeeQueryResponseDto>(new GetEmployeeQuery(), cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("Get current employee profile")
        .WithDescription(
            """
            **Authorization** — Bearer JWT (`Authorization: Bearer <token>`).

            **Request** — no body; identity is taken from the authenticated user.

            **Response** — `200 OK` with `GetEmployeeQueryResponseDto`: `userId`, `profileId`, `firstName`, `lastName`, `dateOfBirth`, `genderId`, `phoneNumber`, `email`, `snss`, `address`.

            **Errors** — `401` when the token is missing or invalid.
            """)
        .Produces<GetEmployeeQueryResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(new AuthorizeAttribute
        {
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
        });

        endpoints.MapPatch("/employee-info", async (UpdateEmployeeCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<UpdateEmployeeCommand, GetEmployeeQueryResponseDto>(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("Update current employee profile")
        .WithDescription(
            """
            **Authorization** — Bearer JWT.

            **Request body (JSON)** — `UpdateEmployeeCommand`
            - `firstName`, `lastName`, `dateOfBirth`, `phoneNumber`, `email` (required)
            - `genderId` (int)
            - `snss`, `address` (optional strings)
            - `currentPassword`, `newPassword`, `confirmNewPassword` (optional; use when changing password)

            **Response** — `200 OK` with updated `GetEmployeeQueryResponseDto` (same shape as GET employee-info).

            **Errors** — `401` when the token is missing or invalid.
            """)
        .Produces<GetEmployeeQueryResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(new AuthorizeAttribute
        {
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
        });

        endpoints.MapGet("/roles", async (IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<GetRolesQuery, LookupResponseDto>(new GetRolesQuery(), cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("roles reference data")
        .WithDescription(
            """

            **Response** — `200 OK` with `LookupResponseDto`: `lookups`, a list of `LookupDto<string>` items (`value`, `text`).
            """)
        .Produces<LookupResponseDto>(StatusCodes.Status200OK)
        .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageUser}" });

        endpoints.MapPatch("/roles", async (AssignRolesCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<AssignRolesCommand, bool>(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("assign roles to the user")
        .WithDescription(
           """
            **Authorization** — Bearer JWT (user must admin or have permission manage users.

            userId in the route identifies the user to update roles for.
           
           **Request body (JSON)** — AssignRolesCommand
           -  `userId` (required)
           - `roles` (list of strings (ids)

           
           **Response** — `200 OK` with boolean to indicate if the api is success.
           
           **Errors** — `401` when the token is missing or invalid.
           """)
        .Produces<bool>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageUser}" });

        endpoints.MapPatch("/status", async (SwitchEmployeeCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<SwitchEmployeeCommand, bool>(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("activate or deactivate user")
        .WithDescription(
           """
            **Authorization** — Bearer JWT (user must admin or have permission manage users.

            userId in the route identifies the user to update roles for.
            statusId in the route identifies the status to switch (true for activate, false for deactivate).

           
           **Response** — `200 OK` with boolean to indicate if the api is success.
           
           **Errors** — `401` when the token is missing or invalid.
           """)
        .Produces<bool>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(new AuthorizeAttribute { Roles = $"{Roles.Admin},{Roles.ManageUser}" });

        endpoints.MapPost("/reset-password-request", async (RequestResetPasswordCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<RequestResetPasswordCommand, bool>(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("reset password request for employees")
        .WithDescription(
            """
            **Request body (JSON)** — `RequestResetPasswordCommand`
            - `email`, (required strings)


            **Response** — `200 OK` with boolean true for success and false for fail.
            """)
        .Produces<CreateEmployeeResponseDto>(StatusCodes.Status200OK);

        endpoints.MapPost("/reset-password", async (ResetPasswordCommand command, IGatewayProcessor gateway, CancellationToken cancellationToken) =>
        {
            var result = await gateway.ProcessAsync<ResetPasswordCommand, bool>(command, cancellationToken);

            return Results.Ok(result);
        })
        .WithTags(Tag)
        .WithSummary("reset password operation for employees")
        .WithDescription(
            """
            **Request body (JSON)** — `ResetPasswordCommand`
            - `email`, `token`, `newPassword`, `confirmPassword` (required strings)


            **Response** — `200 OK` with boolean true for success and false for fail.
            """)
        .Produces<CreateEmployeeResponseDto>(StatusCodes.Status200OK);

    }
}
