using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Roles.GetRoles;

public class GetRolesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/roles", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetRolesQuery());
                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("GetRoles")
            .WithTags("Roles")
            .RequireAuthorization("Permission:roles.read");
    }
}
