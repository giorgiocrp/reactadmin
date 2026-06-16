using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Permissions.GetPermissions;

public record GetPermissionsQuery : IRequest<Result<IReadOnlyList<PermissionDto>>>;

public record PermissionDto(Guid Id, string Code, string Description);
