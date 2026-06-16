using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.RefreshToken;

public record RefreshTokenCommand : IRequest<Result<RefreshTokenResponse>>;

public record RefreshTokenResponse(string AccessToken, DateTime ExpiresAt);
