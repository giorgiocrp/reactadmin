using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.CreateAdGroupMapping;

public record CreateAdGroupMappingCommand(string AdGroupName, Guid RoleId) : IRequest<Result<AdGroupMappingCreatedDto>>;

public record AdGroupMappingCreatedDto(Guid Id, string AdGroupName, Guid RoleId);
