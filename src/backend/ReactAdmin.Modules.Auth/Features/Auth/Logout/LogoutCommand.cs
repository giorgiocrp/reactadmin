using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Auth.Logout;

public record LogoutCommand : IRequest<Result>;
