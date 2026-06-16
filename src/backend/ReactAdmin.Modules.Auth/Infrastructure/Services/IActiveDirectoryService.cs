namespace ReactAdmin.Modules.Auth.Infrastructure.Services;

public record AdUserInfo(
    string ObjectId,
    string Username,
    string DisplayName,
    string Email,
    IReadOnlyList<string> Groups);

public interface IActiveDirectoryService
{
    Task<AdUserInfo?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default);

    Task<AdUserInfo?> GetUserByWindowsIdentityAsync(string identityName, CancellationToken cancellationToken = default);
}
