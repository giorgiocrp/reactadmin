using System.Security.Claims;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.GetMe;

public class GetMeQueryHandler(
    IHttpContextAccessor httpContextAccessor,
    AuthDbContext dbContext) : IRequestHandler<GetMeQuery, Result<MeResponse>>
{
    public async Task<Result<MeResponse>> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return Result<MeResponse>.Failure("Non autenticato.", 401);
        }

        var userId = principal.GetUserId();
        if (userId is null)
        {
            return Result<MeResponse>.Failure("Token non valido.", 401);
        }

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result<MeResponse>.Failure("Utente non trovato.", 404);
        }

        var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct().OrderBy(r => r).ToList();
        var permissions = principal.GetPermissions().OrderBy(p => p).ToList();

        return Result<MeResponse>.Success(new MeResponse(
            user.Id,
            user.Username,
            user.DisplayName,
            user.Email,
            roles,
            permissions));
    }
}
