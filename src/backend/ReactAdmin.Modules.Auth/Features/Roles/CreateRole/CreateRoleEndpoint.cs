using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Roles.CreateRole;

public class CreateRoleEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/roles", async (CreateRoleRequest request, IMediator mediator) =>
            {
                var result = await mediator.Send(new CreateRoleCommand(request.Name, request.Description));
                return result.IsSuccess
                    ? Results.Created($"/api/roles/{result.Value!.Id}", result.Value)
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("CreateRole")
            .WithTags("Roles")
            .RequireAuthorization("Permission:roles.write");
    }
}

public record CreateRoleRequest(string Name, string Description);
