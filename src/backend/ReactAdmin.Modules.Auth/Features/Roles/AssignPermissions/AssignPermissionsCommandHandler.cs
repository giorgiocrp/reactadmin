using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Domain.Entities;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.AssignPermissions;

public class AssignPermissionsCommandHandler(AuthDbContext dbContext) : IRequestHandler<AssignPermissionsCommand, Result>
{
    public async Task<Result> Handle(AssignPermissionsCommand request, CancellationToken cancellationToken)
    {
        var role = await dbContext.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role is null)
        {
            return Result.Failure("Ruolo non trovato.", 404);
        }

        var requestedCodes = request.PermissionCodes
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var permissions = await dbContext.Permissions
            .Where(p => requestedCodes.Contains(p.Code))
            .ToListAsync(cancellationToken);

        if (permissions.Count != requestedCodes.Count)
        {
            return Result.Failure("Uno o più permessi non sono validi.");
        }

        dbContext.RolePermissions.RemoveRange(role.RolePermissions);

        foreach (var permission in permissions)
        {
            role.RolePermissions.Add(new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permission.Id
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
