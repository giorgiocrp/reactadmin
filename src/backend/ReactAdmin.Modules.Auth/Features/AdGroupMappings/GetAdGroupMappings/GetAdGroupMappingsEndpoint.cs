using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.GetAdGroupMappings;

public class GetAdGroupMappingsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/ad-group-mappings", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAdGroupMappingsQuery());
                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("GetAdGroupMappings")
            .WithTags("AdGroupMappings")
            .RequireAuthorization("Permission:ad-mappings.read");
    }
}
