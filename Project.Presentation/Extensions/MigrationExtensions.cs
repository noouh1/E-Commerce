using Microsoft.EntityFrameworkCore;
using Project.Infrastructure.Data;

namespace Project.Presentation.Extensions;

public static class MigrationExtensions
{
    /// <summary>
    /// Applies pending EF Core migrations on startup. Turn it off with
    /// <c>Database:ApplyMigrations=false</c> when migrations are applied by a deployment step instead.
    /// </summary>
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        var configuration = app.ApplicationServices.GetRequiredService<IConfiguration>();
        if (!configuration.GetValue("Database:ApplyMigrations", true))
        {
            return;
        }

        using IServiceScope scope = app.ApplicationServices.CreateScope();

        using ApplicationDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        dbContext.Database.Migrate();
    }
}
