using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.Logout;

public class LogoutCommandHandler(
    IHttpContextAccessor httpContextAccessor,
    AuthDbContext dbContext) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HTTP context is not available.");

        var refreshTokenValue = httpContext.Request.GetRefreshTokenFromCookie();
        if (!string.IsNullOrWhiteSpace(refreshTokenValue))
        {
            var storedToken = await dbContext.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == refreshTokenValue, cancellationToken);

            if (storedToken is not null)
            {
                storedToken.RevokedAt = DateTime.UtcNow;
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        httpContext.Response.Cookies.DeleteRefreshTokenCookie();
        return Result.Success();
    }
}
