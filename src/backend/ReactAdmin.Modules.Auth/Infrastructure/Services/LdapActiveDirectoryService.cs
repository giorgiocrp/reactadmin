using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ReactAdmin.Modules.Auth.Infrastructure.Services;

public class ActiveDirectoryOptions
{
    public const string SectionName = "ActiveDirectory";

    public string Domain { get; set; } = string.Empty;
    public string LdapPath { get; set; } = string.Empty;
    public string? ServiceAccount { get; set; }
    public string? ServicePassword { get; set; }
}

public class LdapActiveDirectoryService(
    IOptions<ActiveDirectoryOptions> options,
    ILogger<LdapActiveDirectoryService> logger) : IActiveDirectoryService
{
    public Task<AdUserInfo?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        logger.LogWarning(
            "LDAP lookup for user {Username} is not implemented yet. Configure mock AD for development.",
            username);

        return Task.FromResult<AdUserInfo?>(null);
    }

    public Task<AdUserInfo?> GetUserByWindowsIdentityAsync(string identityName, CancellationToken cancellationToken = default)
    {
        logger.LogWarning(
            "LDAP lookup for identity {Identity} is not implemented yet. Domain: {Domain}, LdapPath: {LdapPath}",
            identityName,
            options.Value.Domain,
            options.Value.LdapPath);

        return Task.FromResult<AdUserInfo?>(null);
    }
}
