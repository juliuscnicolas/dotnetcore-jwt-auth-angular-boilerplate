using JwtAuthApi.Application.Abstractions.Persistence;
using JwtAuthApi.Domain.Entities;
using MongoDB.Driver;

namespace JwtAuthApi.Infrastructure.Persistence.Repositories;

public class ApplicationUserRepository(MongoDbContext context) : IApplicationUserRepository
{
    public async Task<ApplicationUser?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        return await context.Users.Find(user => user.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToUpperInvariant();
        return await context.Users.Find(user => user.NormalizedEmail == normalizedEmail).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken)
    {
        var normalizedUserName = userName.Trim().ToUpperInvariant();
        return await context.Users.Find(user => user.NormalizedUserName == normalizedUserName).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Users.Find(FilterDefinition<ApplicationUser>.Empty)
            .SortBy(user => user.Email)
            .ToListAsync(cancellationToken);
    }

    public async Task CreateAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        await context.Users.InsertOneAsync(user, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        await context.Users.ReplaceOneAsync(existing => existing.Id == user.Id, user, cancellationToken: cancellationToken);
    }

    public async Task EnsureIndexesAsync(CancellationToken cancellationToken)
    {
        var emailIndex = new CreateIndexModel<ApplicationUser>(
            Builders<ApplicationUser>.IndexKeys.Ascending(user => user.NormalizedEmail),
            new CreateIndexOptions { Unique = true, Name = "ux_users_normalized_email" });

        var userNameIndex = new CreateIndexModel<ApplicationUser>(
            Builders<ApplicationUser>.IndexKeys.Ascending(user => user.NormalizedUserName),
            new CreateIndexOptions { Unique = true, Name = "ux_users_normalized_username" });

        await context.Users.Indexes.CreateManyAsync([emailIndex, userNameIndex], cancellationToken);
    }
}