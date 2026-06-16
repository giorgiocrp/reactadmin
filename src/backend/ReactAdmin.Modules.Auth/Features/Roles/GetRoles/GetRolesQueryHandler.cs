using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.GetRoles;

public class GetRolesQueryHandler(AuthDbContext dbContext) : IRequestHandler<GetRolesQuery, Result<IReadOnlyList<RoleDto>>>
{
    public async Task<Result<IReadOnlyList<RoleDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await dbContext.Roles
            .AsNoTracking()
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto(
                r.Id,
                r.Name,
                r.Description,
                r.RolePermissions.Select(rp => rp.Permission.Code).OrderBy(p => p).ToList()))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<RoleDto>>.Success(roles);
    }
}
