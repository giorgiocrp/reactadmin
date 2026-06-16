using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Permissions.GetPermissions;

public class GetPermissionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/permissions", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetPermissionsQuery());
                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("GetPermissions")
            .WithTags("Permissions")
            .RequireAuthorization("Permission:permissions.read");
    }
}
