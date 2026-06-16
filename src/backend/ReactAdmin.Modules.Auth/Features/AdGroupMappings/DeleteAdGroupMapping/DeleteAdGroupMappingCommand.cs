using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.DeleteAdGroupMapping;

public record DeleteAdGroupMappingCommand(Guid Id) : IRequest<Result>;
