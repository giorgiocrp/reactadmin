using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth.Features.Auth.Logout;

public class LogoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/logout", async (IMediator mediator) =>
            {
                await mediator.Send(new LogoutCommand());
                return Results.NoContent();
            })
            .WithName("Logout")
            .WithTags("Auth")
            .RequireAuthorization();
    }
}
