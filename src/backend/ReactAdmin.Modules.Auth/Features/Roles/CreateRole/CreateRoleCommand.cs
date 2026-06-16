using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.CreateRole;

public record CreateRoleCommand(string Name, string Description) : IRequest<Result<RoleCreatedDto>>;

public record RoleCreatedDto(Guid Id, string Name, string Description);
