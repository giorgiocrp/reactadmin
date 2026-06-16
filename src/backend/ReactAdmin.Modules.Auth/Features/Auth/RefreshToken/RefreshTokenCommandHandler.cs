using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ReactAdmin.Modules.Auth.Infrastructure;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Modules.Auth.Infrastructure.Services;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.RefreshToken;

public class RefreshTokenCommandHandler(
    IHttpContextAccessor httpContextAccessor,
    AuthDbContext dbContext,
    IJwtTokenService jwtTokenService,
    IRolePermissionResolver rolePermissionResolver,
    IActiveDirectoryService activeDirectoryService,
    IOptions<JwtOptions> jwtOptions,
    IHostEnvironment environment) : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HTTP context is not available.");

        var refreshTokenValue = httpContext.Request.GetRefreshTokenFromCookie();
        if (string.IsNullOrWhiteSpace(refreshTokenValue))
        {
            return Result<RefreshTokenResponse>.Failure("Refresh token mancante.", 401);
        }

        var storedToken = await dbContext.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == refreshTokenValue, cancellationToken);

        if (storedToken is null || !storedToken.IsActive)
        {
            return Result<RefreshTokenResponse>.Failure("Refresh token non valido.", 401);
        }

        storedToken.RevokedAt = DateTime.UtcNow;

        var roles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var permissions = httpContext.User.GetPermissions();

        if (roles.Count == 0 || permissions.Count == 0)
        {
            var adUser = await activeDirectoryService.GetUserByUsernameAsync(storedToken.User.Username, cancellationToken)
                ?? await activeDirectoryService.GetUserByWindowsIdentityAsync(storedToken.User.Username, cancellationToken);

            if (adUser is not null)
            {
                var authorization = await rolePermissionResolver.ResolveFromAdGroupsAsync(adUser.Groups, cancellationToken);
                roles = authorization.Roles.ToList();
                permissions = authorization.Permissions.ToList();
            }
        }

        var tokens = jwtTokenService.GenerateTokens(
            storedToken.User.Id,
            storedToken.User.Username,
            storedToken.User.DisplayName,
            storedToken.User.Email,
            roles,
            permissions);

        var newRefreshToken = new Domain.Entities.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = storedToken.UserId,
            Token = tokens.RefreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays)
        };

        dbContext.RefreshTokens.Add(newRefreshToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        httpContext.Response.Cookies.SetRefreshTokenCookie(tokens.RefreshToken, newRefreshToken.ExpiresAt, environment.IsDevelopment());

        return Result<RefreshTokenResponse>.Success(new RefreshTokenResponse(tokens.AccessToken, tokens.AccessTokenExpiresAt));
    }
}
