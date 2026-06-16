using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.GetRoles;

public record GetRolesQuery : IRequest<Result<IReadOnlyList<RoleDto>>>;

public record RoleDto(Guid Id, string Name, string Description, IReadOnlyList<string> Permissions);
