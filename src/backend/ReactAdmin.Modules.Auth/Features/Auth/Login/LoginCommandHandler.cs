using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using ReactAdmin.Modules.Auth.Domain.Entities;
using ReactAdmin.Modules.Auth.Infrastructure;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Modules.Auth.Infrastructure.Services;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.Login;

public class LoginCommandHandler(
    IHttpContextAccessor httpContextAccessor,
    IActiveDirectoryService activeDirectoryService,
    IRolePermissionResolver rolePermissionResolver,
    IJwtTokenService jwtTokenService,
    AuthDbContext dbContext,
    IOptions<JwtOptions> jwtOptions,
    IHostEnvironment environment) : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HTTP context is not available.");

        var adUser = await ResolveAdUserAsync(request.Username, httpContext.User, cancellationToken);
        if (adUser is null)
        {
            return Result<LoginResponse>.Failure("Utente non trovato in Active Directory.", 401);
        }

        var authorization = await rolePermissionResolver.ResolveFromAdGroupsAsync(adUser.Groups, cancellationToken);
        if (authorization.Roles.Count == 0)
        {
            return Result<LoginResponse>.Failure("Nessun ruolo associato ai gruppi AD dell'utente.", 403);
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.AdObjectId == adUser.ObjectId, cancellationToken);

        if (user is null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                AdObjectId = adUser.ObjectId,
                Username = adUser.Username,
                DisplayName = adUser.DisplayName,
                Email = adUser.Email,
                CreatedAt = DateTime.UtcNow
            };
            dbContext.Users.Add(user);
        }
        else
        {
            user.Username = adUser.Username;
            user.DisplayName = adUser.DisplayName;
            user.Email = adUser.Email;
        }

        user.LastLoginAt = DateTime.UtcNow;

        var tokens = jwtTokenService.GenerateTokens(
            user.Id,
            user.Username,
            user.DisplayName,
            user.Email,
            authorization.Roles,
            authorization.Permissions);

        var refreshToken = new Domain.Entities.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = tokens.RefreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays)
        };

        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        httpContext.Response.Cookies.SetRefreshTokenCookie(tokens.RefreshToken, refreshToken.ExpiresAt, environment.IsDevelopment());

        return Result<LoginResponse>.Success(new LoginResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAt,
            new UserDto(user.Id, user.Username, user.DisplayName, user.Email),
            authorization.Roles,
            authorization.Permissions));
    }

    private async Task<AdUserInfo?> ResolveAdUserAsync(string? username, ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        if (environment.IsDevelopment() && !string.IsNullOrWhiteSpace(username))
        {
            return await activeDirectoryService.GetUserByUsernameAsync(username, cancellationToken);
        }

        var identityName = principal.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(identityName))
        {
            return await activeDirectoryService.GetUserByWindowsIdentityAsync(identityName, cancellationToken);
        }

        if (environment.IsDevelopment() && !string.IsNullOrWhiteSpace(username))
        {
            return await activeDirectoryService.GetUserByUsernameAsync(username, cancellationToken);
        }

        return null;
    }
}
