using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.UpdateRole;

public class UpdateRoleCommandHandler(AuthDbContext dbContext) : IRequestHandler<UpdateRoleCommand, Result>
{
    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await dbContext.Roles.FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
        if (role is null)
        {
            return Result.Failure("Ruolo non trovato.", 404);
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure("Il nome del ruolo è obbligatorio.");
        }

        var duplicate = await dbContext.Roles.AnyAsync(
            r => r.Id != request.Id && r.Name == request.Name,
            cancellationToken);

        if (duplicate)
        {
            return Result.Failure("Esiste già un ruolo con lo stesso nome.", 409);
        }

        role.Name = request.Name.Trim();
        role.Description = request.Description?.Trim() ?? string.Empty;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
