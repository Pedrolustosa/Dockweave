using Dockweave.Application.Interfaces;
using Dockweave.Domain.Enums;
using Dockweave.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Dockweave.Infrastructure.Services;

public sealed class UserSessionValidator(AppDbContext db) : IUserSessionValidator
{
    public async Task<bool> IsSessionValidAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await db.Users.AsNoTracking().AnyAsync(u => u.Id == userId && u.Status == UserStatus.Active, cancellationToken);
    }
}
