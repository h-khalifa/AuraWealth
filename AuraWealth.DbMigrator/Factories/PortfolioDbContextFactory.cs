using AuraWealth.PortfolioTrading.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AuraWealth.DbMigrator.Factories
{
    internal class PortfolioDbContextFactory
        : IDesignTimeDbContextFactory<PortfolioDbContext>
    {
        public PortfolioDbContext CreateDbContext(string[] args)
        {
            // appsettings.json -> User Secrets -> environment variables (later ones override earlier)
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddUserSecrets<PortfolioDbContextFactory>(optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("AuraWealthDb")
                ?? throw new InvalidOperationException("Connection string 'AuraWealthDb' is missing.");

            var builder = new DbContextOptionsBuilder<PortfolioDbContext>();

            // Store the migrations in this project (Migrations/Portfolio)
            builder.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(PortfolioDbContextFactory).Assembly.FullName);
                sql.EnableRetryOnFailure();
            });

            return new PortfolioDbContext(builder.Options);
        }
    }
}