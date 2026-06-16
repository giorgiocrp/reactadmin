namespace ReactAdmin.Modules.Auth.Infrastructure.Services;

public record TokenPair(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt);

public interface IJwtTokenService
{
    TokenPair GenerateTokens(Guid userId, string username, string displayName, string email, IEnumerable<string> roles, IEnumerable<string> permissions);
}
