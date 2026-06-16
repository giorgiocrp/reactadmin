using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Roles.DeleteRole;

public class DeleteRoleEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/roles/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new DeleteRoleCommand(id));
                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("DeleteRole")
            .WithTags("Roles")
            .RequireAuthorization("Permission:roles.write");
    }
}
