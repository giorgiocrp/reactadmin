using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.CreateAdGroupMapping;

public class CreateAdGroupMappingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/ad-group-mappings", async (CreateAdGroupMappingRequest request, IMediator mediator) =>
            {
                var result = await mediator.Send(new CreateAdGroupMappingCommand(request.AdGroupName, request.RoleId));
                return result.IsSuccess
                    ? Results.Created($"/api/ad-group-mappings/{result.Value!.Id}", result.Value)
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("CreateAdGroupMapping")
            .WithTags("AdGroupMappings")
            .RequireAuthorization("Permission:ad-mappings.write");
    }
}

public record CreateAdGroupMappingRequest(string AdGroupName, Guid RoleId);
