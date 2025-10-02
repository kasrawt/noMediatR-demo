namespace API.Infrastructure;

public sealed class DatabaseMigrator(IServiceScopeFactory scopeFactory, ILogger<DatabaseMigrator> logger)
{
    public async Task MigrateAsync(CancellationToken ct = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            // NOTE: In real projects, prefer applying EF Core migrations:
            // await dbContext.Database.MigrateAsync(ct);
            //
            // EnsureCreatedAsync is mainly for demos/tests; it creates the schema directly
            // from the model and bypasses the migration history, which prevents evolving
            // the schema with future migrations on relational providers.
            await dbContext.Database.EnsureCreatedAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database migration failed.");
            throw;
        }
    }
}