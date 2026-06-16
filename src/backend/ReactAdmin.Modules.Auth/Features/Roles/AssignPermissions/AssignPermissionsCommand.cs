using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.AssignPermissions;

public record AssignPermissionsCommand(Guid RoleId, IReadOnlyList<string> PermissionCodes) : IRequest<Result>;
