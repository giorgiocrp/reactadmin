using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Auth.RefreshToken;

public class RefreshTokenEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/refresh", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new RefreshTokenCommand());
                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            })
            .WithName("RefreshToken")
            .WithTags("Auth")
            .AllowAnonymous();
    }
}
