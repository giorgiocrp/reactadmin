using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Domain.Entities;
using ReactAdmin.Modules.Auth.Infrastructure.Data;

namespace ReactAdmin.Modules.Auth.Infrastructure.Data.Seeding;

public static class AuthDataSeeder
{
    private static readonly Guid AdministratorRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid ManagerRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid UserRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static async Task SeedAsync(AuthDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await SeedPermissionsAsync(dbContext, cancellationToken);
        await SeedRolesAsync(dbContext, cancellationToken);
        await SeedAdGroupMappingsAsync(dbContext, cancellationToken);
    }

    private static async Task SeedPermissionsAsync(AuthDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.Permissions.AnyAsync(cancellationToken))
        {
            return;
        }

        var permissions = new[]
        {
            new Permission { Id = Guid.NewGuid(), Code = "dashboard.view", Description = "Visualizza la dashboard" },
            new Permission { Id = Guid.NewGuid(), Code = "roles.read", Description = "Legge i ruoli" },
            new Permission { Id = Guid.NewGuid(), Code = "roles.write", Description = "Gestisce i ruoli" },
            new Permission { Id = Guid.NewGuid(), Code = "permissions.read", Description = "Legge i permessi" },
            new Permission { Id = Guid.NewGuid(), Code = "ad-mappings.read", Description = "Legge le mappature gruppi AD" },
            new Permission { Id = Guid.NewGuid(), Code = "ad-mappings.write", Description = "Gestisce le mappature gruppi AD" }
        };

        dbContext.Permissions.AddRange(permissions);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedRolesAsync(AuthDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.Roles.AnyAsync(cancellationToken))
        {
            return;
        }

        var permissions = await dbContext.Permissions.AsNoTracking().ToListAsync(cancellationToken);
        var permissionByCode = permissions.ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase);

        var administrator = new Role
        {
            Id = AdministratorRoleId,
            Name = "Administrator",
            Description = "Accesso completo al sistema"
        };

        var manager = new Role
        {
            Id = ManagerRoleId,
            Name = "Manager",
            Description = "Gestione operativa"
        };

        var user = new Role
        {
            Id = UserRoleId,
            Name = "User",
            Description = "Utente standard"
        };

        dbContext.Roles.AddRange(administrator, manager, user);
        await dbContext.SaveChangesAsync(cancellationToken);

        var rolePermissions = new List<RolePermission>();

        foreach (var permission in permissions)
        {
            rolePermissions.Add(new RolePermission { RoleId = administrator.Id, PermissionId = permission.Id });
        }

        foreach (var code in new[] { "dashboard.view", "roles.read", "permissions.read", "ad-mappings.read" })
        {
            rolePermissions.Add(new RolePermission { RoleId = manager.Id, PermissionId = permissionByCode[code].Id });
        }

        rolePermissions.Add(new RolePermission { RoleId = user.Id, PermissionId = permissionByCode["dashboard.view"].Id });

        dbContext.RolePermissions.AddRange(rolePermissions);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedAdGroupMappingsAsync(AuthDbContext dbContext, CancellationToken cancellationToken)
    {
        if (await dbContext.AdGroupRoleMappings.AnyAsync(cancellationToken))
        {
            return;
        }

        var mappings = new[]
        {
            new AdGroupRoleMapping { Id = Guid.NewGuid(), AdGroupName = "DOMAIN\\Admins", RoleId = AdministratorRoleId },
            new AdGroupRoleMapping { Id = Guid.NewGuid(), AdGroupName = "DOMAIN\\App-Admins", RoleId = AdministratorRoleId },
            new AdGroupRoleMapping { Id = Guid.NewGuid(), AdGroupName = "DOMAIN\\App-Managers", RoleId = ManagerRoleId },
            new AdGroupRoleMapping { Id = Guid.NewGuid(), AdGroupName = "DOMAIN\\App-Users", RoleId = UserRoleId }
        };

        dbContext.AdGroupRoleMappings.AddRange(mappings);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
