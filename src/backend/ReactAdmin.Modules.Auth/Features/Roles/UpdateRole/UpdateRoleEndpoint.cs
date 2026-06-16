using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Roles.UpdateRole;

public class UpdateRoleEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/roles/{id:guid}", async (Guid id, UpdateRoleRequest request, IMediator mediator) =>
            {
                var result = await mediator.Send(new UpdateRoleCommand(id, request.Name, request.Description));
                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("UpdateRole")
            .WithTags("Roles")
            .RequireAuthorization("Permission:roles.write");
    }
}

public record UpdateRoleRequest(string Name, string Description);
