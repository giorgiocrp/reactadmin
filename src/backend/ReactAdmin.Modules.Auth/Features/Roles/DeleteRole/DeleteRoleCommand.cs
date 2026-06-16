using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.DeleteRole;

public record DeleteRoleCommand(Guid Id) : IRequest<Result>;
