using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.AdGroupMappings.DeleteAdGroupMapping;

public class DeleteAdGroupMappingCommandHandler(AuthDbContext dbContext) : IRequestHandler<DeleteAdGroupMappingCommand, Result>
{
    public async Task<Result> Handle(DeleteAdGroupMappingCommand request, CancellationToken cancellationToken)
    {
        var mapping = await dbContext.AdGroupRoleMappings.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (mapping is null)
        {
            return Result.Failure("Mappatura non trovata.", 404);
        }

        dbContext.AdGroupRoleMappings.Remove(mapping);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
