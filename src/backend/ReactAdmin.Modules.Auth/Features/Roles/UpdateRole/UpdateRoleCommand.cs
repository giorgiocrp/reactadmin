using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.UpdateRole;

public record UpdateRoleCommand(Guid Id, string Name, string Description) : IRequest<Result>;
