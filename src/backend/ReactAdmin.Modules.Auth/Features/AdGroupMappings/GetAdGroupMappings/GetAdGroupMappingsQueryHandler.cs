using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.GetAdGroupMappings;

public class GetAdGroupMappingsQueryHandler(AuthDbContext dbContext) : IRequestHandler<GetAdGroupMappingsQuery, Result<IReadOnlyList<AdGroupMappingDto>>>
{
    public async Task<Result<IReadOnlyList<AdGroupMappingDto>>> Handle(GetAdGroupMappingsQuery request, CancellationToken cancellationToken)
    {
        var mappings = await dbContext.AdGroupRoleMappings
            .AsNoTracking()
            .Include(m => m.Role)
            .OrderBy(m => m.AdGroupName)
            .Select(m => new AdGroupMappingDto(m.Id, m.AdGroupName, m.RoleId, m.Role.Name))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AdGroupMappingDto>>.Success(mappings);
    }
}
