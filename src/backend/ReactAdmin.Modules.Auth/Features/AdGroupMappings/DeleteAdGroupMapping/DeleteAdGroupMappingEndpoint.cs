using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.DeleteAdGroupMapping;

public class DeleteAdGroupMappingEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/ad-group-mappings/{id:guid}", async (Guid id, IMediator mediator) =>
            {
                var result = await mediator.Send(new DeleteAdGroupMappingCommand(id));
                return result.IsSuccess
                    ? Results.NoContent()
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("DeleteAdGroupMapping")
            .WithTags("AdGroupMappings")
            .RequireAuthorization("Permission:ad-mappings.write");
    }
}
