using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure.Data;

namespace ReactAdmin.Modules.Auth.Infrastructure.Services;

public record ResolvedAuthorization(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions);

public interface IRolePermissionResolver
{
    Task<ResolvedAuthorization> ResolveFromAdGroupsAsync(IEnumerable<string> adGroups, CancellationToken cancellationToken = default);
}

public class RolePermissionResolver(AuthDbContext dbContext) : IRolePermissionResolver
{
    public async Task<ResolvedAuthorization> ResolveFromAdGroupsAsync(
        IEnumerable<string> adGroups,
        CancellationToken cancellationToken = default)
    {
        var groupList = adGroups
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (groupList.Count == 0)
        {
            return new ResolvedAuthorization([], []);
        }

        var roleIds = await dbContext.AdGroupRoleMappings
            .AsNoTracking()
            .Where(m => groupList.Contains(m.AdGroupName))
            .Select(m => m.RoleId)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (roleIds.Count == 0)
        {
            return new ResolvedAuthorization([], []);
        }

        var roles = await dbContext.Roles
            .AsNoTracking()
            .Where(r => roleIds.Contains(r.Id))
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .ToListAsync(cancellationToken);

        var roleNames = roles.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(r => r).ToList();
        var permissions = roles
            .SelectMany(r => r.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(p => p)
            .ToList();

        return new ResolvedAuthorization(roleNames, permissions);
    }
}
