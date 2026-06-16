using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Permissions.GetPermissions;

public class GetPermissionsQueryHandler(AuthDbContext dbContext) : IRequestHandler<GetPermissionsQuery, Result<IReadOnlyList<PermissionDto>>>
{
    public async Task<Result<IReadOnlyList<PermissionDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        var permissions = await dbContext.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Code)
            .Select(p => new PermissionDto(p.Id, p.Code, p.Description))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PermissionDto>>.Success(permissions);
    }
}
