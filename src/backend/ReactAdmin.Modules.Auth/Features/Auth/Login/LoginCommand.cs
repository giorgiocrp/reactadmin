using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.Login;

public record LoginCommand(string? Username) : IRequest<Result<LoginResponse>>;

public record LoginResponse(
    string AccessToken,
    DateTime ExpiresAt,
    UserDto User,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

public record UserDto(Guid Id, string Username, string DisplayName, string Email);
