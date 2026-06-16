namespace ReactAdmin.Modules.Auth.Domain.Entities;

public class Role
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = [];
    public ICollection<AdGroupRoleMapping> AdGroupRoleMappings { get; set; } = [];
}
