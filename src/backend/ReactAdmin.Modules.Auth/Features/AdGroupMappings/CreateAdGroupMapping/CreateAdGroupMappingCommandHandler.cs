using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Domain.Entities;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.CreateAdGroupMapping;

public class CreateAdGroupMappingCommandHandler(AuthDbContext dbContext) : IRequestHandler<CreateAdGroupMappingCommand, Result<AdGroupMappingCreatedDto>>
{
    public async Task<Result<AdGroupMappingCreatedDto>> Handle(CreateAdGroupMappingCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.AdGroupName))
        {
            return Result<AdGroupMappingCreatedDto>.Failure("Il nome del gruppo AD è obbligatorio.");
        }

        var roleExists = await dbContext.Roles.AnyAsync(r => r.Id == request.RoleId, cancellationToken);
        if (!roleExists)
        {
            return Result<AdGroupMappingCreatedDto>.Failure("Ruolo non trovato.", 404);
        }

        var adGroupName = request.AdGroupName.Trim();
        var exists = await dbContext.AdGroupRoleMappings.AnyAsync(m => m.AdGroupName == adGroupName, cancellationToken);
        if (exists)
        {
            return Result<AdGroupMappingCreatedDto>.Failure("Mappatura già esistente.", 409);
        }

        var mapping = new AdGroupRoleMapping
        {
            Id = Guid.NewGuid(),
            AdGroupName = adGroupName,
            RoleId = request.RoleId
        };

        dbContext.AdGroupRoleMappings.Add(mapping);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<AdGroupMappingCreatedDto>.Success(new AdGroupMappingCreatedDto(mapping.Id, mapping.AdGroupName, mapping.RoleId));
    }
}
