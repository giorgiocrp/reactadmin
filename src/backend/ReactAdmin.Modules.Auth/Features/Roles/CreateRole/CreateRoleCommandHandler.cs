using MediatR;
using Microsoft.EntityFrameworkCore;
using ReactAdmin.Modules.Auth.Domain.Entities;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Shared.Results;

namespace ReactAdmin.Modules.Auth.Features.Roles.CreateRole;

public class CreateRoleCommandHandler(AuthDbContext dbContext) : IRequestHandler<CreateRoleCommand, Result<RoleCreatedDto>>
{
    public async Task<Result<RoleCreatedDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<RoleCreatedDto>.Failure("Il nome del ruolo è obbligatorio.");
        }

        var exists = await dbContext.Roles.AnyAsync(r => r.Name == request.Name, cancellationToken);
        if (exists)
        {
            return Result<RoleCreatedDto>.Failure("Ruolo già esistente.", 409);
        }

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty
        };

        dbContext.Roles.Add(role);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<RoleCreatedDto>.Success(new RoleCreatedDto(role.Id, role.Name, role.Description));
    }
}
