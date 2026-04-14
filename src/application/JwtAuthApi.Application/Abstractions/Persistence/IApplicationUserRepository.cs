using JwtAuthApi.Domain.Entities;

namespace JwtAuthApi.Application.Abstractions.Persistence;

public interface IApplicationUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken);

    Task CreateAsync(ApplicationUser user, CancellationToken cancellationToken);

    Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken);

    Task EnsureIndexesAsync(CancellationToken cancellationToken);
}