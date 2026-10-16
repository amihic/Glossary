using Glossary.Infrastructure.Persistence;
using Glossary.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Api.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<GlossaryDbContext>();

        await dbContext.Database.MigrateAsync();

        var seeder = scope.ServiceProvider.GetRequiredService<GlossaryDbSeeder>();

        await seeder.SeedAsync();
    }
}
