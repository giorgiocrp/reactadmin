using MediatR;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.GetAdGroupMappings;

public record GetAdGroupMappingsQuery : IRequest<Result<IReadOnlyList<AdGroupMappingDto>>>;

public record AdGroupMappingDto(Guid Id, string AdGroupName, Guid RoleId, string RoleName);
