using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Roles.AssignPermissions;

public class AssignPermissionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/roles/{id:guid}/permissions", async (Guid id, AssignPermissionsRequest request, IMediator mediator) =>
            {
                var result = await mediator.Send(new AssignPermissionsCommand(id, request.PermissionCodes));
                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("AssignPermissions")
            .WithTags("Roles")
            .RequireAuthorization("Permission:roles.write");
    }
}

public record AssignPermissionsRequest(IReadOnlyList<string> PermissionCodes);
