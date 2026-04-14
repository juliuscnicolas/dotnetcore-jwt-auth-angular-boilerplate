using JwtAuthApi.Domain.Entities;
using JwtAuthApi.Infrastructure.Options;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace JwtAuthApi.Infrastructure.Persistence;

public class MongoDbContext(IMongoClient mongoClient, IOptions<MongoDbOptions> options)
{
    private readonly MongoDbOptions _options = options.Value;
    private readonly IMongoDatabase _database = mongoClient.GetDatabase(options.Value.DatabaseName);

    public IMongoCollection<ApplicationUser> Users =>
        _database.GetCollection<ApplicationUser>(_options.UsersCollectionName);
}