namespace JwtAuthApi.Infrastructure.Options;

public class MongoDbOptions
{
    public const string SectionName = "MongoDb";

    public string ConnectionString { get; set; } = "mongodb://localhost:27017";

    public string DatabaseName { get; set; } = "jwt-auth-api";

    public string UsersCollectionName { get; set; } = "users";
}