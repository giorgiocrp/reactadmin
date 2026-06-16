using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Routing;
using ReactAdmin.Shared.Abstractions;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.Login;

public class LoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", async (LoginRequest? request, IMediator mediator, IHostEnvironment environment) =>
            {
                if (environment.IsDevelopment() && string.IsNullOrWhiteSpace(request?.Username))
                {
                    return Results.BadRequest(new { error = "In development, specificare username (admin, manager, user)." });
                }

                var result = await mediator.Send(new LoginCommand(request?.Username));
                return ToHttpResult(result);
            })
            .WithName("Login")
            .WithTags("Auth")
            .AllowAnonymous();
    }

    internal static IResult ToHttpResult(Result<LoginResponse> result) =>
        result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
}

public record LoginRequest(string? Username);
