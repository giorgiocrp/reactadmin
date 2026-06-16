using Microsoft.AspNetCore.Routing;

namespace ReactAdmin.Shared.Abstractions;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
