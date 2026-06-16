using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.GetMe;

public record GetMeQuery : IRequest<Result<MeResponse>>;

public record MeResponse(
    Guid Id,
    string Username,
    string DisplayName,
    string Email,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
