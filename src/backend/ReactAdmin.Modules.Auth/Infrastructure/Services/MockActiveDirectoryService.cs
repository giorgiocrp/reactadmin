using Microsoft.Extensions.Hosting;

namespace ReactAdmin.Modules.Auth.Infrastructure.Services;

public class MockActiveDirectoryService(IHostEnvironment environment) : IActiveDirectoryService
{
    private static readonly Dictionary<string, AdUserInfo> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        ["admin"] = new(
            "mock-admin-001",
            "DOMAIN\\admin",
            "Amministratore Sistema",
            "admin@domain.local",
            ["DOMAIN\\Admins", "DOMAIN\\App-Admins"]),
        ["manager"] = new(
            "mock-manager-001",
            "DOMAIN\\manager",
            "Manager Applicativo",
            "manager@domain.local",
            ["DOMAIN\\App-Managers"]),
        ["user"] = new(
            "mock-user-001",
            "DOMAIN\\user",
            "Utente Standard",
            "user@domain.local",
            ["DOMAIN\\App-Users"])
    };

    public Task<AdUserInfo?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        if (!environment.IsDevelopment())
        {
            return Task.FromResult<AdUserInfo?>(null);
        }

        var key = Normalize(username);
        Users.TryGetValue(key, out var user);
        return Task.FromResult(user);
    }

    public Task<AdUserInfo?> GetUserByWindowsIdentityAsync(string identityName, CancellationToken cancellationToken = default)
    {
        if (!environment.IsDevelopment())
        {
            return Task.FromResult<AdUserInfo?>(null);
        }

        var key = Normalize(identityName);
        if (Users.TryGetValue(key, out var user))
        {
            return Task.FromResult<AdUserInfo?>(user);
        }

        foreach (var candidate in Users.Values)
        {
            if (candidate.Username.Equals(identityName, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult<AdUserInfo?>(candidate);
            }
        }

        return Task.FromResult<AdUserInfo?>(null);
    }

    private static string Normalize(string value)
    {
        var username = value;
        var separator = username.IndexOf('\\');
        if (separator >= 0)
        {
            username = username[(separator + 1)..];
        }

        return username;
    }
}
