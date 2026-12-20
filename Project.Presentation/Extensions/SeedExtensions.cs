using Project.Infrastructure.Data;

namespace Project.Presentation.Extensions;

public static class SeedExtensions
{
    /// <summary>
    /// Inserts demo categories and products when the database is empty.
    /// Development only: the sample data is meant for exploring Swagger, not for production.
    /// Disable it with <c>Database:Seed=false</c>.
    /// </summary>
    public static void SeedDatabase(this IApplicationBuilder app)
    {
        var configuration = app.ApplicationServices.GetRequiredService<IConfiguration>();
        var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();

        var seedOutsideDevelopment = configuration.GetValue("Database:SeedOutsideDevelopment", false);

        if (!configuration.GetValue("Database:Seed", true))
        {
            return;
        }

        if (!environment.IsDevelopment() && !seedOutsideDevelopment)
        {
            return;
        }

        try
        {
            using var scope = app.ApplicationServices.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            DatabaseSeeder.SeedAsync(dbContext).GetAwaiter().GetResult();
        }
        catch (Exception exception)
        {
            app.ApplicationServices
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(typeof(SeedExtensions))
                .LogWarning(exception, "Skipping the demo data seed because the database is not reachable.");
        }
    }
}
