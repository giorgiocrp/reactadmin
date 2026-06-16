namespace ReactAdmin.Modules.Auth.Domain.Entities;

public class AdGroupRoleMapping
{
    public Guid Id { get; set; }
    public string AdGroupName { get; set; } = string.Empty;
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
